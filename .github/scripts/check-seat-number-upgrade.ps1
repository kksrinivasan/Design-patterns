$ErrorActionPreference = 'Stop'
Set-Location $env:BUYER_ROOT

function Read-SeatDb([string]$sql) {
    $connection = [System.Data.SqlClient.SqlConnection]::new($env:COMPANION_RAILWAYRESERVATION_CONNECTION_STRING)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = $sql
            $command.ExecuteScalar()
        } finally { $command.Dispose() }
    } finally { $connection.Dispose() }
}

function Assert-Equal($actual, $expected, [string]$message) {
    if ($actual -ne $expected) { throw "$message. Expected '$expected'; got '$actual'." }
}

function Run-RailwaySetup {
    $script = Get-Content -Raw 'examples/04-railway-reservation/database/setup.sql'
    $connection = [System.Data.SqlClient.SqlConnection]::new($env:COMPANION_RAILWAYRESERVATION_CONNECTION_STRING)
    try {
        $connection.Open()
        foreach ($batch in [regex]::Split($script, '(?im)^[ \t]*GO[ \t]*\r?$')) {
            if (![string]::IsNullOrWhiteSpace($batch)) {
                $command = $connection.CreateCommand()
                try {
                    $command.CommandText = $batch
                    [void]$command.ExecuteNonQuery()
                } finally { $command.Dispose() }
            }
        }
    } finally { $connection.Dispose() }
}

Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Application]::SetUnhandledExceptionMode([System.Windows.Forms.UnhandledExceptionMode]::ThrowException)
$exe = Resolve-Path 'examples/04-railway-reservation/desktop/projRailwayReservation/bin/Release/projRailwayReservation.exe'
$library = [Reflection.Assembly]::LoadFrom($exe.Path)
$seatForm = $library.GetType('projRailwayReservation.frmSeatMaster', $true)
$privateInstance = [Reflection.BindingFlags]'Instance,NonPublic'
$save = $seatForm.GetMethod('SaveSeat', $privateInstance)
$delete = $seatForm.GetMethod('DeleteSeat', $privateInstance)
$refresh = $seatForm.GetMethod('PopulateSeatCombo', $privateInstance)
$refreshPassengers = $seatForm.GetMethod('PopulatePassengerCombo', $privateInstance)


function Choose-Seat($form, [string]$seatNo, [string]$price) {
    $combo = $form.Controls.Find('cmbSeatNumber', $true)[0]
    $combo.SelectedItem = $seatNo
    Assert-Equal $combo.SelectedItem $seatNo 'Seat must be selectable'
    $form.Controls.Find('cmbAvailableStatus', $true)[0].SelectedItem = 'BOOKED'
    $form.Controls.Find('txtPerSeatBookingAmount', $true)[0].Text = $price
}

Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SeatMaster') AND name = 'SeatId'") 0 'Fresh setup must omit SeatId'
Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'A1'") 1 'Fresh setup must seed A1'
Run-RailwaySetup
Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'A1'") 1 'Rerunning setup duplicated the seed'

$form = [Activator]::CreateInstance($seatForm)
try {
    $form.Show()
    [System.Windows.Forms.Application]::DoEvents()
    Assert-Equal $form.Controls.Find('cmbSeatNumber', $true)[0].SelectedItem 'A1' 'Fresh window must show A1'
    Assert-Equal $form.Controls.Find('cmbClassType', $true)[0].SelectedItem 'Standard' 'Fresh window must read Standard'
    Choose-Seat $form 'S1' '20'
    [void]$save.Invoke($form, @())
    [void]$refresh.Invoke($form, @('S1'))
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber IN ('A1','S1') AND BookingId = 'BOOK-001'") 2 'S1 should save without replacing A1'
    Assert-Equal (Read-SeatDb "SELECT TotalBookedAmount FROM dbo.TrainBookingInfo WHERE TrainId = 1 AND BookingId = 'BOOK-001'") 55 'Total must sum 35 and 20'
    Choose-Seat $form 'S1' '30'
    [void]$save.Invoke($form, @())
    Assert-Equal (Read-SeatDb "SELECT PerSeatBookingAmount FROM dbo.SeatMaster WHERE SeatNumber = 'S1' AND BookingId = 'BOOK-001'") 30 'Edit must update the existing seat'
    Assert-Equal (Read-SeatDb "SELECT TotalBookedAmount FROM dbo.TrainBookingInfo WHERE TrainId = 1 AND BookingId = 'BOOK-001'") 65 'Total must sum 35 and 30'
    Assert-Equal (Read-SeatDb "SELECT SeatMasterIdDet.exist('/TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/objBooking/BookingMaster/objSeat/SeatMaster/SeatId') FROM dbo.SeatMaster WHERE SeatNumber = 'S1'") 0 'New seat XML must omit SeatId'
    Write-Host 'PASS: compiled form opens A1, adds S1, edits S1 and saves the correct totals 55 and 65'

    [void](Read-SeatDb @'
CREATE TRIGGER dbo.ProbeRejectBookingUpdate ON dbo.TrainBookingInfo AFTER UPDATE AS
BEGIN
    THROW 51000, 'Verification trigger blocked the booking-total update.', 1;
END;
'@)
    try {
        Choose-Seat $form 'S1' '40'
        try {
            [void]$save.Invoke($form, @())
            throw 'The verification trigger should have blocked the save.'
        } catch {
            if ($_.Exception.GetBaseException().Message -notmatch 'Verification trigger blocked') { throw }
        }
        Assert-Equal (Read-SeatDb "SELECT PerSeatBookingAmount FROM dbo.SeatMaster WHERE SeatNumber = 'S1' AND BookingId = 'BOOK-001'") 30 'Failed save changed the original seat'
        Assert-Equal (Read-SeatDb "SELECT TotalBookedAmount FROM dbo.TrainBookingInfo WHERE TrainId = 1 AND BookingId = 'BOOK-001'") 65 'Failed save changed booking total'
        Write-Host 'PASS: a deliberately failed update preserved the saved seat and total'
    } finally { [void](Read-SeatDb 'DROP TRIGGER dbo.ProbeRejectBookingUpdate') }

    [void](Read-SeatDb "UPDATE dbo.PassengerMaster SET PassengerName = REPLICATE('N', 51) WHERE PassengerId = 1")
    try {
        [void]$refreshPassengers.Invoke($form, @())
        Choose-Seat $form 'S1' '40'
        try {
            [void]$save.Invoke($form, @())
            throw 'An oversized passenger name must fail instead of shortening silently.'
        } catch {
            if ($_.Exception.GetBaseException().Message -notmatch 'truncated') { throw }
        }
        Assert-Equal (Read-SeatDb "SELECT PerSeatBookingAmount FROM dbo.SeatMaster WHERE SeatNumber = 'S1' AND BookingId = 'BOOK-001'") 30 'An oversized name must leave the saved seat intact'
        Write-Host 'PASS: an oversized passenger name was rejected without changing the saved seat'
    } finally {
        [void](Read-SeatDb "UPDATE dbo.PassengerMaster SET PassengerName = 'Sam Rowan' WHERE PassengerId = 1")
        [void]$refreshPassengers.Invoke($form, @())
    }

    [void]$delete.Invoke($form, @())
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'S1' AND BookingId = 'BOOK-001'") 0 'Delete must remove S1'
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'A1' AND BookingId = 'BOOK-001'") 1 'Delete must preserve A1'
    Assert-Equal (Read-SeatDb "SELECT TotalBookedAmount FROM dbo.TrainBookingInfo WHERE TrainId = 1 AND BookingId = 'BOOK-001'") 35 'Delete must restore the total to 35'
    Write-Host 'PASS: deleting S1 preserves A1 and returns the booking total to 35'

    Choose-Seat $form 'S2' '45'
    [void]$save.Invoke($form, @())
} finally { $form.Close(); $form.Dispose() }

[void](Read-SeatDb 'ALTER TABLE dbo.SeatMaster ADD SeatId int NULL')
[void](Read-SeatDb "UPDATE dbo.SeatMaster SET SeatId = CASE WHEN SeatNumber = 'A1' THEN 41 ELSE 42 END")
[void](Read-SeatDb 'ALTER TABLE dbo.SeatMaster ALTER COLUMN SeatId int NOT NULL')
$inventory = "SELECT CONCAT(SeatNumber, ':', SeatId, ':', CONVERT(varchar(20), PerSeatBookingAmount), ':', CONVERT(varchar(max), SeatMasterIdDet)) FROM dbo.SeatMaster WHERE SeatNumber = "
$beforeA1 = Read-SeatDb ($inventory + "'A1'")
$beforeS2 = Read-SeatDb ($inventory + "'S2'")
Run-RailwaySetup
Run-RailwaySetup
Assert-Equal (Read-SeatDb "SELECT CONVERT(int, is_nullable) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SeatMaster') AND name = 'SeatId'") 1 'Upgrade must make the old field optional'
Assert-Equal (Read-SeatDb ($inventory + "'A1'")) $beforeA1 'Upgrade changed A1'
Assert-Equal (Read-SeatDb ($inventory + "'S2'")) $beforeS2 'Upgrade changed S2'
Assert-Equal (Read-SeatDb 'SELECT COUNT(*) FROM dbo.SeatMaster') 2 'Upgrade changed the number of seats'
$form = [Activator]::CreateInstance($seatForm)
try {
    $form.Show()
    [System.Windows.Forms.Application]::DoEvents()
    Choose-Seat $form 'S3' '15'
    [void]$save.Invoke($form, @())
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'S3' AND SeatId IS NULL") 1 'Upgrade must accept a new seat without an ID'
    Write-Host 'PASS: two existing seats and their historical IDs survived two setup runs, and S3 saved without a numeric ID'
} finally { $form.Close(); $form.Dispose() }

$pending = @{
    BookingId='REVIEW-PENDING'; TrainId=1; TrainInfo='Companion Express'; BoardingStationName='Dublin Central'
    BoardingStationId=1; BookingDate=[datetime]::Today; DateOfJourney=[datetime]::Today.AddDays(1)
    BookingStatus='Confirmed'; DestinationStationName='Cork Central'
}
foreach ($item in $pending.GetEnumerator()) { $seatForm.GetField($item.Key).SetValue($null, $item.Value) }
$form = [Activator]::CreateInstance($seatForm)
try {
    $form.Show()
    [System.Windows.Forms.Application]::DoEvents()
    Choose-Seat $form 'S4' '12'
    [void]$save.Invoke($form, @())
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'S4' AND BookingId = 'REVIEW-PENDING'") 1 'The in-progress booking must still accept a seat'
    Assert-Equal (Read-SeatDb "SELECT COUNT(*) FROM dbo.TrainBookingInfo WHERE BookingId = 'REVIEW-PENDING'") 0 'Seat save must not create the parent booking'
    Write-Host 'PASS: the Add Seat entry point works while a booking is still being prepared'
} finally { $form.Close(); $form.Dispose() }
