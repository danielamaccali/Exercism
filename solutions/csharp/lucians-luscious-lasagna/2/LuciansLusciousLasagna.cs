class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        int timeExpected = 40;
        return timeExpected;
    }
    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int ovenTime)
    {
        int remainingMinutes = ExpectedMinutesInOven() - ovenTime;
        return remainingMinutes;
    }
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layers)
    {
        int preparationTime = layers * 2;
        return preparationTime;
    }
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layers, int ovenMinutes)
    {
        int elapseTime = PreparationTimeInMinutes(layers) + ovenMinutes;
        return elapseTime;
    }
}
