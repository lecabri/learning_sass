class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    // TODO: define the 'RemainingMinutesInOven()' method
       public int RemainingMinutesInOven(int ecoulees)
    {
        return (ExpectedMinutesInOven()-ecoulees);
    }

    // TODO: define the 'PreparationTimeInMinutes()' method
          public int PreparationTimeInMinutes(int couches)
    {
        return (couches * 2);
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method
            public int ElapsedTimeInMinutes(int couches,int ecoulees)
    {
        return (PreparationTimeInMinutes(couches) + ecoulees);
    }
}
