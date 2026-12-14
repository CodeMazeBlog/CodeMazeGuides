﻿using System.Globalization;

// The comments in the article show en-US output, so the sample pins that culture.
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

var date1 = new DateTime(2022, 02, 14, 10, 40, 00);
var date2 = new DateTime(2018, 10, 18, 11, 23, 34);

Console.WriteLine("Full Date:");
Console.WriteLine(date1.ToString()); //2/14/2022 10:40:00 AM
Console.WriteLine(date2.ToString()); //10/18/2018 11:23:34 AM

Console.WriteLine("Only .Date part:");
Console.WriteLine(date1.Date.ToString()); //2/14/2022 12:00:00 AM
Console.WriteLine(date2.Date.ToString()); //10/18/2018 12:00:00 AM

var today = DateTime.Today;
Console.WriteLine(today.TimeOfDay); //00:00:00
Console.WriteLine(today == DateTime.Now.Date); //True

var utcNow = DateTime.UtcNow;
Console.WriteLine(utcNow.Date.Kind); //Utc

Console.WriteLine("Hide the time part:");
Console.WriteLine(date1.Date.ToString("MM/dd/yyyy")); //02/14/2022
Console.WriteLine(date2.Date.ToString("dd/MM/yyyy")); //18/10/2018

var invariant = System.Globalization.CultureInfo.InvariantCulture;
Console.WriteLine(date1.ToString("MM/dd/yyyy", invariant)); //02/14/2022

var date3 = new DateTime(2022, 02, 14, 10, 40, 00);
Console.WriteLine("Short Date Value:");
Console.WriteLine(date3.Date.ToShortDateString()); //2/14/2022

var date = new DateTime(2021, 7, 8, 11, 10, 9);
var dateOnly = new DateOnly(date.Year, date.Month, date.Day);

Console.WriteLine(dateOnly); //7/8/2021

var fromDateTime = DateOnly.FromDateTime(date);
Console.WriteLine(fromDateTime == dateOnly); //True

var may12 = new DateTime(2022, 5, 12, 10, 15, 11);

Console.WriteLine(String.Format("{0:d}", may12)); //5/12/2022
Console.WriteLine(String.Format("{0:D}", may12)); //Thursday, May 12, 2022

var april10 = new DateTime(2022, 4, 10, 10, 15, 11);

Console.WriteLine(String.Format("{0:dd-MM-yy}", april10)); //10-04-22
Console.WriteLine(String.Format("{0:ddd, dd MM yy}", april10)); //Sun, 10 04 22
Console.WriteLine(String.Format("{0:dd MMM yyyy}", april10)); //10 Apr 2022
Console.WriteLine(String.Format("{0:ddd, dd MMMM, yyyy}", april10)); //Sun, 10 April, 2022
