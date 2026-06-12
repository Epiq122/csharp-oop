var internationalPizzaDay23 = new DateTime(2023, 2, 9);
Console.WriteLine($"Year is {internationalPizzaDay23.Year}");
Console.WriteLine($"Month is {internationalPizzaDay23.Month}");
Console.WriteLine($"Day is {internationalPizzaDay23.Day}");
Console.WriteLine($"Day of the week is {internationalPizzaDay23.DayOfWeek}");

var internationalPizzaDay26 = internationalPizzaDay23.AddYears(3);
Console.WriteLine($"Year is {internationalPizzaDay26.Year}");