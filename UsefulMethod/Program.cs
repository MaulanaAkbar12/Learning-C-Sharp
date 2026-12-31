String fullName = "Maulana Akbar";
String phoneNumber = "081-23456-7890";

// for changing the case of the string
fullName = fullName.ToUpper();
fullName = fullName.ToLower();
Console.WriteLine(fullName);


// replace something in the string
phoneNumber = phoneNumber.Replace("-", "");
Console.WriteLine(phoneNumber);

// insert something in the string
String userName = fullName.Insert(0, "@");
Console.WriteLine(userName);

// check the length of the string
Console.WriteLine(fullName.Length);


// extract a portion of the string
String firstName = fullName.Substring(0, 7);
Console.WriteLine(firstName);
String lastName = fullName.Substring(8, 5);
Console.WriteLine(lastName);

Console.ReadKey();