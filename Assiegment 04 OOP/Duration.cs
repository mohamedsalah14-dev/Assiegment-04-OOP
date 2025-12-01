using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiegment_04_OOP
{
    internal class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
        public Duration()
        {
            
        }
        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours; Minutes = minutes; Seconds = seconds;
        }
        public override string ToString()
        {
            return $"Hours:{Hours}::Minutes:{Minutes}::Seconds:{Seconds}";

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Hours, Minutes, Seconds);
        }
        public static Duration operator +(Duration d1, Duration d2)
        {
            Duration Result = new Duration()
            {
                Hours = (d1?.Hours??0) + (d2?.Hours??0),
                Minutes = (d1?.Minutes??0) + (d2?.Minutes??0),
                Seconds = (d1?.Seconds??0) + (d2?.Seconds??0),
            };
            return Result ; 
        
        }
        public static Duration operator +(Duration d1, int Number)
        {
            Duration Result = new Duration()
            {
                Hours = d1.Hours+Number,

                Minutes = d1.Minutes+Number,    
                Seconds = d1.Seconds+Number 
            };
            return Result;

        }
        public static Duration operator ++(Duration duration)
        {
            return duration++;
        }
        public static Duration operator -(Duration d1, int Number)
        {
            Duration Result = new Duration()
            {
                Hours = d1.Hours - Number,

                Minutes = d1.Minutes - Number,
                Seconds = d1.Seconds - Number
            };
            return Result;

        }
        public static explicit operator DateTime(Duration d)
        {
            
            int totalSeconds = d.Hours * 3600 + d.Minutes * 60 + d.Seconds;

          
   


            return DateTime.Today.AddSeconds(totalSeconds);
        }

    }
}
