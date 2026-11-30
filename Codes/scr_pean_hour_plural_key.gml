function scr_pean_hour_plural_key()
{
    var hours = abs(floor(argument0));
    var mod100 = hours mod 100;
    var mod10 = hours mod 10;

    if (mod10 == 1 && mod100 != 11)
    {
        return "pean_hour_one";
    }
    if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14))
    {
        return "pean_hour_few";
    }
    return "pean_hour_many";
}
