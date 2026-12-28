using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ReCivil
{
    internal static class Coordinates
    {
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        static readonly Regex Dms=new Regex(@"^([+\-]?)([0-9]{1,3})(?:\s*[°度:]\s*|\s+)([0-9]{1,2})(?:\s*['′分:]\s*|\s+)([0-9]{1,2}(?:\.[0-9]+)?)\s*[""″秒]?$");
        public static bool Number(string raw,out double value)
        {
            return double.TryParse((raw??"").Trim().Replace('−','-').Replace(',','.'),
                NumberStyles.AllowLeadingSign|NumberStyles.AllowDecimalPoint,Inv,out value)
                && !double.IsInfinity(value) && !double.IsNaN(value);
        }
        public static bool Valid(double lat,double lon) => Math.Abs(lat)<=90 && Math.Abs(lon)<=180;

        public static bool Parse(string raw,bool latitude,bool dms,out double value)
        {
            value=0;
            string s=(raw??"").Trim().ToUpperInvariant().Replace('−','-').Replace(',','.')
                .Replace("北纬","N").Replace("南纬","S").Replace("东经","E").Replace("西经","W")
                .Replace("北緯","N").Replace("南緯","S").Replace("東經","E").Replace("西經","W");
            if(s.Length==0 || s.Length>64)return false;
            bool prefix="NSEW".IndexOf(s[0])>=0;
            char dir=prefix?s[0]:s[s.Length-1];
            bool signed="NSEW".IndexOf(dir)>=0;
            if(signed)
            {
                if((latitude?"NS":"EW").IndexOf(dir)<0)return false;
                s=(prefix?s.Substring(1):s.Substring(0,s.Length-1)).Trim();
                if(s.StartsWith("-") || s.StartsWith("+"))return false;
            }
            bool minus=dir=='S'||dir=='W';
            if(dms)
            {
                var m=Dms.Match(s);
                if(!m.Success || !Number(m.Groups[2].Value,out var deg) ||
                    !Number(m.Groups[3].Value,out var min) || !Number(m.Groups[4].Value,out var sec) ||
                    min>=60 || sec>=60)return false;
                value=deg+(min+sec/60)/60;
                minus|=m.Groups[1].Value=="-";
            }
            else if(!Number(s.EndsWith("°")?s.Substring(0,s.Length-1):s,out value))return false;
            if(minus)value=-value;
            return Math.Abs(value)<=(latitude?90:180);
        }
        public static string Format(double value,bool latitude,bool dms)
        {
            if(!dms)return value.ToString("0.########",Inv);
            long ms=(long)Math.Round(Math.Abs(value)*3600000);
            return string.Format(Inv,"{0}° {1:00}′ {2:00.###}″ {3}",ms/3600000,ms/60000%60,
                ms%60000/1000.0,(latitude?"NS":"EW")[value<0?1:0]);
        }
        public static double Distance(double a,double b,double c,double d,double radius)
        {
            const double k=Math.PI/180;
            double lat=Math.Sin((a-c)*k*.5),lon=Math.Sin((b-d)*k*.5);
            return 2*radius*Math.Asin(Math.Min(1,Math.Sqrt(lat*lat+Math.Cos(a*k)*Math.Cos(c*k)*lon*lon)));
        }
    }
}
