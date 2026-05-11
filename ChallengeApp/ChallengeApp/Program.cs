string name = "Ewa";
var age = 30;
bool kobieta = true;


if (name == "Ewa" && age == 30)


{
    Console.WriteLine("Ewa lat 30 ");
}


else if (kobieta == true && age < 30)


{
    Console.WriteLine("Kobieta ponizej 30 lat");
}
else if (kobieta != true && age < 18)


{
    Console.WriteLine("Niepelnoletni mezczyzna");
}