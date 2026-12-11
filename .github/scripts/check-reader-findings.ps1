param([ValidateSet('Main','Bach','Student')][string]$Part = 'Main')

$ErrorActionPreference = 'Stop'
Set-Location $env:BUYER_ROOT
$misses = 0

function Confirm-Finding($name, [scriptblock]$check) {
    try {
        $detail = & $check
        Write-Host "CONFIRMED [$name] $($detail -join ' ')"
    } catch {
        $script:misses++
        Write-Host "UNVERIFIED [$name] $($_.Exception.GetBaseException().Message)"
    }
}

function Assert-True([bool]$condition, [string]$message) {
    if (!$condition) { throw $message }
}

function Read-Db([string]$name, [string]$query) {
    $connectionString = [Environment]::GetEnvironmentVariable("COMPANION_" + $name + "_CONNECTION_STRING")
    $connection = [System.Data.SqlClient.SqlConnection]::new($connectionString)
    try {
        $connection.Open()
        $command = $connection.CreateCommand()
        try {
            $command.CommandText = $query
            $command.ExecuteScalar()
        } finally { $command.Dispose() }
    } finally { $connection.Dispose() }
}

Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.Application]::SetUnhandledExceptionMode([System.Windows.Forms.UnhandledExceptionMode]::ThrowException)

function Show-ExpectError([string]$assemblyPath, [string]$type, [string]$expected) {
    $assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path $assemblyPath).Path)
    $form = [Activator]::CreateInstance($assembly.GetType($type, $true))
    try {
        try {
            $form.Show()
            [System.Windows.Forms.Application]::DoEvents()
        } catch {
            $messages = @()
            for ($errorObject = $_.Exception; $null -ne $errorObject; $errorObject = $errorObject.InnerException) {
                $messages += $errorObject.Message
            }
            $all = $messages -join ' | '
            Assert-True ($all -match $expected) "Unexpected screen error: $all"
            return $all
        }
        throw 'The form opened without the expected error.'
    } finally { $form.Dispose() }
}

if ($Part -eq 'Bach') {
    Confirm-Finding 'Bach Flower patient screen' {
        Show-ExpectError 'examples/02-bach-flower/src/BACHFLOWERXML/bin/Release/BACHFLOWERXML.dll' 'BACHFLOWERXML.frmPatientMaster' 'AGRIMONY'
    }
    if ($misses -gt 0) { throw 'Bach Flower screen check did not confirm the expected error.' }
    return
}

if ($Part -eq 'Student') {
    Confirm-Finding 'Student Enrollment desktop screen' {
        Show-ExpectError 'examples/01-student-enrollment/desktop/projStudentEnrollment/bin/Release/projStudentEnrollment.exe' 'projStudentEnrollment.frmEnrollmentMaster' 'Enrollment xmlns|was not expected'
    }
    if ($misses -gt 0) { throw 'Student Enrollment screen check did not confirm the expected error.' }
    return
}

Confirm-Finding 'Student desktop XML reader rejects the sample' {
    $sample = Read-Db 'STUDENTENROLLMENT' 'SELECT TOP (1) CONVERT(varchar(max), EnrollmentIdDet) FROM dbo.EnrollmentMaster'
    $assemblyPath = 'examples/01-student-enrollment/desktop/projStudentEnrollment/bin/Release/projStudentEnrollment.exe'
    $assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path $assemblyPath).Path)
    $type = $assembly.GetTypes() | Where-Object Name -EQ Student | Select-Object -First 1
    Assert-True ($null -ne $type) 'Compiled Student type missing.'
    $serializer = New-Object System.Xml.Serialization.XmlSerializer -ArgumentList $type
    $reader = [System.IO.StringReader]::new($sample)
    try {
        try {
            [void]$serializer.Deserialize($reader)
        } catch {
            $message = $_.Exception.GetBaseException().Message
            Assert-True ($message -match 'Enrollment xmlns|was not expected') "Unexpected XML error: $message"
            return "The actual compiled Student serializer rejects the supplied sample: $message"
        }
    } finally { $reader.Dispose() }
    throw 'The compiled serializer accepted the sample.'
}

Confirm-Finding 'Student report starter data' {
    $value = Read-Db 'STUDENTENROLLMENT' "SELECT CONCAT(COUNT(*),'/',SUM(CONVERT(int, EnrollmentIdDet.exist('/Student/StudentName')))) FROM dbo.EnrollmentMaster"
    Assert-True ($value -eq '1/0') "Expected 1 row and 0 report matches, got $value"
    "SQL Server found $value sample rows / rows with the student name the reports look for."
}

Confirm-Finding 'Railway report starter data' {
    $value = Read-Db 'RAILWAYRESERVATION' @'
SELECT CONCAT(
    (SELECT COUNT(*) FROM dbo.SeatMaster), '/', (SELECT SUM(CONVERT(int, SeatMasterIdDet.exist('/TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName'))) FROM dbo.SeatMaster), ' seats, ',
    (SELECT COUNT(*) FROM dbo.TrainBookingInfo), '/', (SELECT SUM(CONVERT(int, TrainIdBookingIdDetXML.exist('/TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/TrainName'))) FROM dbo.TrainBookingInfo), ' bookings, ',
    (SELECT COUNT(*) FROM dbo.TrainScheduleMaster), '/', (SELECT SUM(CONVERT(int, TrainScheduleIdDet.exist('/TrainMaster/objStation/StationMaster/objSchedule/ScheduleMaster/StationName'))) FROM dbo.TrainScheduleMaster), ' schedules')
'@
    Assert-True ($value -eq '1/0 seats, 1/0 bookings, 2/0 schedules') "Unexpected SQL result: $value"
    "$value (stored / recognized by report lookups)."
}

Confirm-Finding 'Student second subject rejected' {
    $number = Read-Db 'STUDENTENROLLMENT' @'
BEGIN TRANSACTION;
BEGIN TRY
    INSERT dbo.EnrollmentMaster
        (EnrollmentId, StudentId, StudentName, SubjectCode, SubjectName, FacultyId, FacultyName, EnrollmentIdDet, SecuredMarks, TotalMarks)
    SELECT TOP (1) EnrollmentId, StudentId, StudentName, SubjectCode + 1, SubjectName, FacultyId, FacultyName, EnrollmentIdDet, SecuredMarks, TotalMarks
    FROM dbo.EnrollmentMaster;
    SELECT 0;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER();
END CATCH;
ROLLBACK TRANSACTION;
'@
    Assert-True ($number -eq 2627) "Expected duplicate enrollment error 2627, got $number"
    "SQL Server rejected a distinct second subject under the existing enrollment number (error $number)."
}

Confirm-Finding 'Railway sample booking ID parsing' {
    $bookingId = Read-Db 'RAILWAYRESERVATION' 'SELECT TOP (1) BookingId FROM dbo.SeatMaster ORDER BY BookingId DESC'
    try {
        [void][int]::Parse($bookingId.Substring(1))
    } catch {
        Assert-True ($bookingId -eq 'BOOK-001') "Unexpected booking ID: $bookingId"
        return "$bookingId becomes '$($bookingId.Substring(1))' and cannot be converted to a number."
    }
    throw "Sample booking ID parsed unexpectedly: $bookingId"
}

Confirm-Finding 'Railway sorts booking IDs as plain text' {
    $highest = Read-Db 'RAILWAYRESERVATION' "SELECT TOP (1) BookingId FROM (VALUES ('B9'), ('B10')) AS v(BookingId) ORDER BY BookingId DESC"
    Assert-True ($highest -eq 'B9') "Unexpected SQL sort result: $highest"
    "SQL picks $highest above B10, so incrementing that choice produces B10 again."
}

Confirm-Finding 'Archive seat save missing a required field' {
    $number = Read-Db 'RAILWAYRESERVATION' @'
BEGIN TRANSACTION;
SELECT TOP (1) * INTO #ReviewSeat FROM dbo.SeatMaster;
DELETE FROM dbo.SeatMaster WHERE SeatId IN (SELECT SeatId FROM #ReviewSeat);
BEGIN TRY
    INSERT dbo.SeatMaster
        (TrainId, BookingId, SeatNumber, AvailableStatus, PassengerId, PassengerName, ClassType, PerSeatBookingAmount, TotalBookedAmount, SeatMasterIdDet)
    SELECT TrainId, BookingId, SeatNumber, AvailableStatus, PassengerId, PassengerName, ClassType, PerSeatBookingAmount, TotalBookedAmount, SeatMasterIdDet
    FROM #ReviewSeat;
    SELECT 0;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER();
END CATCH;
ROLLBACK TRANSACTION;
'@
    Assert-True ($number -eq 515) "Expected missing SeatId error 515, got $number"
    "Using the archive's insert columns, SQL Server refused the seat replacement (error $number)."
}

Confirm-Finding 'Archive availability reads a cancelled seat as occupied' {
    $found = Read-Db 'RAILWAYRESERVATION' @'
BEGIN TRANSACTION;
UPDATE dbo.SeatMaster SET AvailableStatus = 'Cancelled' WHERE SeatNumber = 'A1' AND TrainId = 1;
SELECT COUNT(*) FROM dbo.SeatMaster WHERE SeatNumber = 'A1' AND TrainId = 1;
ROLLBACK TRANSACTION;
'@
    Assert-True ($found -eq 1) "Expected the archive lookup to return a cancelled seat, got $found"
    'The archive lookup returned the cancelled row as a conflict. Its filter uses only seat number and train.'
}

Confirm-Finding 'Railway booking removal can match another train' {
    $affected = Read-Db 'RAILWAYRESERVATION' @'
BEGIN TRANSACTION;
INSERT dbo.TrainBookingInfo
    (TrainId, BookingId, TrainName, BoardingStationName, DestinationStationName, UserId, UserName, BookingStatus, DateOfJourney, BookingDate, TotalBookedAmount, TrainIdBookingIdDetXML)
SELECT TOP (1) 2, BookingId, TrainName, BoardingStationName, DestinationStationName, UserId, UserName, BookingStatus, DateOfJourney, BookingDate, TotalBookedAmount, TrainIdBookingIdDetXML
FROM dbo.TrainBookingInfo WHERE BookingId = 'BOOK-001';
DELETE FROM dbo.TrainBookingInfo WHERE BookingId = 'BOOK-001';
SELECT @@ROWCOUNT;
ROLLBACK TRANSACTION;
'@
    Assert-True ($affected -eq 2) "Expected 2 matching rows, got $affected"
    'A deletion by booking number alone matched two trains. The test rolled back both deletions.'
}

Confirm-Finding 'Railway demo seat not in the chooser' {
    $sample = Read-Db 'RAILWAYRESERVATION' 'SELECT TOP (1) SeatNumber FROM dbo.SeatMaster'
    $source = Get-Content -Raw 'examples/04-railway-reservation/desktop/projRailwayReservation/frmSeatMaster.cs'
    $choices = @([regex]::Matches($source, 'new KeyValuePair<string, string>\("\d+", "(S\d+)"\)') | ForEach-Object { $_.Groups[1].Value })
    Assert-True ($choices.Count -eq 20 -and $choices -notcontains $sample) "Unexpected sample or dropdown: $sample ($($choices.Count) choices)"
    "SQL Server sample is $sample, while the seat chooser code offers $($choices[0])-$($choices[-1])."
}

Confirm-Finding 'Railway fare total repeats the first price' {
    $source = Get-Content -Raw 'examples/04-railway-reservation/desktop/projRailwayReservation/frmSeatMaster.cs'
    $index = [regex]::Match($source, 'TotalBookingAmount = TotalBookingAmount \+ Convert.ToDouble\(dsPopulateGrid.Tables\[0\].Rows\[(\d+)\]')
    Assert-True ($index.Success) 'Published fare calculation could not be located.'
    $fares = @(20, 30)
    $actual = 0
    for ($i = 0; $i -lt $fares.Count; $i++) { $actual += $fares[[int]$index.Groups[1].Value] }
    Assert-True ($actual -eq 40) "Unexpected result: $actual"
    "The published row index yields $actual from fares 20 and 30, which sum to 50."
}

Confirm-Finding 'Railway desktop date strings cannot match' {
    $seat = Get-Content -Raw 'examples/04-railway-reservation/desktop/projRailwayReservation/frmSeatMaster.cs'
    $report = Get-Content -Raw 'examples/04-railway-reservation/desktop/projRailwayReservation/frmTrainSeatReport.cs'
    Assert-True ($seat.Contains('DateOfJourney = DateOfJourney.ToLongDateString()') -and $report.Contains('dtpDateOfJourney.Value.ToShortDateString()')) 'Expected date handling not found.'
    $day = [datetime]::new(2026, 12, 11)
    $culture = [Globalization.CultureInfo]::GetCultureInfo('en-IE')
    $stored = $day.ToString('D', $culture)
    $lookup = $day.ToString('d', $culture)
    Assert-True ($stored -ne $lookup) 'Expected long and short strings to differ.'
    "The same date is saved as '$stored' and searched as '$lookup'."
}

Confirm-Finding 'Shakthi date formatting depends on SQL language' {
    $source = Get-Content -Raw 'examples/03-shakthi-astrology/desktop/ShakthiWindowsApp/frmBirthDayWeddingDay.cs'
    Assert-True ($source.Contains('ToShortDateString()') -and $source.Contains("DAY('")) 'Expected birthday report date handling not found.'
    $date = [datetime]::new(2026, 11, 12)
    $formatted = $date.ToString('d', [Globalization.CultureInfo]::GetCultureInfo('en-IE'))
    Assert-True ($formatted -match '^12[/.-]11[/.-]2026$') "Unexpected regional date text: $formatted"
    $actual = Read-Db 'SHAKTHIJOTHIDAM' "SET DATEFORMAT mdy; SELECT CONVERT(varchar(10), CONVERT(date, '$formatted'), 23);"
    Assert-True ($actual -eq '2026-12-11') "Expected month and day to swap, got $actual"
    "Irish date for 12 November was read as $actual by a month-first SQL session."
}

Confirm-Finding 'Shakthi same-name PDF collision' {
    $source = Get-Content -Raw 'examples/03-shakthi-astrology/desktop/ShakthiWindowsApp/frmCustomerMaster.cs'
    Assert-True ($source -match '(?s)GetOutputFile\(\s*"ShakthiAstrology",\s*CompanionPaths\.SanitizeFileName\(txtCustomerName\.Text\.Trim\(\)\) \+ "\.pdf"\).*?File.Delete\(outputPath\)') 'Could not verify the export filename and deletion in the published code.'
    $exe = Get-ChildItem 'examples/03-shakthi-astrology' -Recurse -Filter ShakthiWindowsApp.exe | Where-Object FullName -Like '*\bin\Release\*' | Select-Object -First 1
    $app = [Reflection.Assembly]::LoadFrom($exe.FullName)
    $method = $app.GetType('CompanionPaths', $true).GetMethod('GetOutputFile')
    $env:COMPANION_OUTPUT_DIR = Join-Path $env:RUNNER_TEMP 'audit-output'
    $path1 = $method.Invoke($null, @('ShakthiAstrology', 'Example Reader.pdf'))
    $path2 = $method.Invoke($null, @('ShakthiAstrology', 'Example Reader.pdf'))
    Assert-True ($path1 -eq $path2) 'Same-name records unexpectedly used different paths.'
    'Real path helper returned the same filename for both records, and the export code deletes an existing file at that path.'
}

function Get-Attributes([string]$tag) {
    $values = @{}
    foreach ($attribute in [regex]::Matches($tag, '([A-Za-z][\w:-]*)\s*=\s*"([^"]*)"')) {
        $values[$attribute.Groups[1].Value] = [Net.WebUtility]::HtmlDecode($attribute.Groups[2].Value)
    }
    $values
}

Confirm-Finding 'Railway web re-checks All Dates after unchecking' {
    $iis = Get-Item -ErrorAction SilentlyContinue 'C:\Program Files\IIS Express\iisexpress.exe'
    if (!$iis) { $iis = Get-Item 'C:\Program Files (x86)\IIS Express\iisexpress.exe' }
    $root = Join-Path $env:BUYER_ROOT 'examples\04-railway-reservation\web\projASPWebRailways'
    $port = 18082
    $iisProcess = Start-Process $iis.FullName -ArgumentList @("/path:""$root""", "/port:$port", '/systray:false') -PassThru
    try {
        $confirmed = @()
        foreach ($page in 'TrainSeatReport.aspx', 'TrainBookingReport.aspx') {
            $url = "http://localhost:$port/$page"
            $response = $null
            foreach ($try in 1..10) {
                try {
                    $response = Invoke-WebRequest $url -UseBasicParsing -TimeoutSec 5
                    break
                } catch {
                    if ($try -eq 10 -or $iisProcess.HasExited) { throw }
                    Start-Sleep -Seconds 2
                }
            }
            $form = @{}
            $checkbox = $null
            foreach ($inputTag in [regex]::Matches($response.Content, '<input\b[^>]*>')) {
                $attrs = Get-Attributes $inputTag.Value
                if (!$attrs['name']) { continue }
                if ($attrs['type'] -eq 'hidden') { $form[$attrs['name']] = [string]$attrs['value'] }
                if ($attrs['name'].EndsWith('$chkAllDates')) {
                    $checkbox = $attrs
                    Assert-True ($inputTag.Value -match '\bchecked\b') "$page All Dates was not initially checked."
                }
                if ($attrs['type'] -eq 'date') { $form[$attrs['name']] = '2026-12-10' }
            }
            foreach ($select in [regex]::Matches($response.Content, '(?s)<select\b(?<tag>[^>]+)>(?<options>.*?)</select>')) {
                $attrs = Get-Attributes $select.Groups['tag'].Value
                $options = [regex]::Matches($select.Groups['options'].Value, '<option\b[^>]*>')
                $choice = $options | Where-Object Value -Match '\bselected\b' | Select-Object -First 1
                if (!$choice -and $options.Count -gt 0) { $choice = $options[0] }
                if ($attrs['name'] -and $choice) {
                    $chosen = Get-Attributes $choice.Value
                    $form[$attrs['name']] = [string]$chosen['value']
                }
            }
            Assert-True ($null -ne $checkbox) "$page checkbox not found."
            $form['__EVENTTARGET'] = $checkbox['name']
            $form['__EVENTARGUMENT'] = ''
            # Browsers omit unchecked checkbox fields when submitting the form.
            $next = Invoke-WebRequest $url -Method Post -Body $form -UseBasicParsing -TimeoutSec 12
            $checkboxAfter = [regex]::Matches($next.Content, '<input\b[^>]*>') | Where-Object { $_.Value -match 'name="[^"]+\$chkAllDates"' } | Select-Object -First 1
            Assert-True ($checkboxAfter -and $checkboxAfter.Value -match '\bchecked\b') "$page did not return All Dates checked."
            $confirmed += $page
        }
        "After an unchecked submission, both pages returned All Dates checked: $($confirmed -join ', ')."
    } finally { if (!$iisProcess.HasExited) { Stop-Process -Id $iisProcess.Id } }
}

if ($misses -gt 0) { throw "$misses finding checks did not confirm the expected result." }
