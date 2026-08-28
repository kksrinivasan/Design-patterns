using System;
using System.Collections.Generic;
using System.Timers;
using static projRailwayReservation.Models.TrainMaster;
using static projRailwayReservation.Models.TrainMaster.StationMaster;
using static projRailwayReservation.Models.TrainMaster.StationMaster.ScheduleMaster;
using static projRailwayReservation.Models.TrainMaster.StationMaster.ScheduleMaster.BookingMaster;
using static projRailwayReservation.Models.TrainMaster.StationMaster.ScheduleMaster.BookingMaster.SeatMaster;

namespace projRailwayReservation.Models
{
    public class TrainMasterMain
    {
        public int TrainID;
        public string TrainNumber;
        public string TrainName;
        public string SourceStation;
        public string DestinationStation;

    }
    public class StationMaster
    {
        public int StationId;
        public string StationName;
        public string StationNumber;
        public string StationLocation;
    }

    public class CopyOfStationMaster
    {
        public int StationId;
        public string StationName;
        public string StationNumber;
        public string StationLocation;
    }

    public class CopyOfScheduleMaster
    {
        public int TrainId;
        public int StationId;
        public string TrainName;
        public string StationName;
        public string DayOfArrival;
        public string DayOfDeparture;
        public DateTime ArrivalTime;
        public DateTime DepartureTime;
        //public List<BookingMaster> objBooking;
    }

    public class ScheduleMaster
    {
        public int TrainId;
        public int StationId;
        public string TrainName;
        public string StationName;
        public string DayOfArrival;
        public string DayOfDeparture;
        public DateTime ArrivalTime;
        public DateTime DepartureTime;
        //public List<BookingMaster> objBooking;
    }

    public class BookingMaster
    {
        public int TrainId;
        public string BookingId;
        public string TrainName;
        public string SourceStationName;
        public string DestinationStationName;
        public string UserId;
        public string UserName;
        public string BookingStatus;
        public DateTime DateOfJourney;
        public DateTime BookingDate;
        public double TotalBookedAmount;
    }

    public class CopyOfBookingMaster
    {
        public int TrainId;
        public string BookingId;
        public string TrainName;
        public string SourceStationName;
        public string DestinationStationName;
        public string UserId;
        public string UserName;
        public string BookingStatus;
        public DateTime DateOfJourney;
        public DateTime BookingDate;
        public double TotalBookedAmount;
    }

    public class SeatMaster
    {
        public int BookingId;
        public int SeatId;
        public string SeatNumber;
        public string ClassType;
        public string AvailabilityStatus;
        public double PerSeatBookingAmount;
    }

    public class CopyOfSeatMaster
    {
        public int BookingId;
        public int SeatId;
        public string SeatNumber;
        public string ClassType;
        public string AvailabilityStatus;
        public double PerSeatBookingAmount;
    }
    public class PassengerMaster
    {
        public int PassengerId;
        public string PassengerName;
        public int Age;
        public string Address;

    }

    public class TrainMaster
    {
        public int TrainID;
        public string TrainNumber;
        public string TrainName;
        public string SourceStation;
        public string DestinationStation;
        public List<StationMaster> objStation;
        public class StationMaster
        {
            public int StationId;
            public string StationName;
            public string StationNumber;
            public string StationLocation;
            public List<ScheduleMaster> objSchedule;

            public class ScheduleMaster
            {
                public int TrainId;
                public int StationId;
                public string TrainName;
                public string StationName;
                public string DayOfArrival;
                public string DayOfDeparture;
                public String ArrivalTime;
                public String DepartureTime;
                public List<BookingMaster> objBooking;
                public class BookingMaster
                {
                    public int TrainId;
                    public string TrainName;
                    public string BookingId;
                    public string BoardingStationName;
                    public string DestinationStationName;
                    public string UserName;
                    public string BookingStatus;
                    public string DateOfJourney;
                    public string BookingDate;
                    public double TotalBookedAmount;
                    public List<SeatMaster> objSeat;
                    public class SeatMaster
                    {
                        public int SeatId;
                        public int TrainId;
                        public string SeatNumber;
                        public string ClassType;
                        public string AvailabilityStatus;
                        public double PerSeatBookedAmount;
                        public double TotalBookedAmount;
                        public List<PassengerMaster> objPassenger;
                        public class PassengerMaster
                        {
                            public int PassengerId;
                            public string PassengerName;
                            public int Age;
                            public string Address;

                        }
                    }


                }
            }

        }

    }

    public class Class1
    {
    }
}


