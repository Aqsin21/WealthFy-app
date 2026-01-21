namespace WealthFy.Domain.Enums
{
    public enum SimulationType:byte
    {
        WhatIf =1,
        HistoricalReplay =2,
        CustomShock =3,
        MonteCarlo =4,
        StressTest =5,
    }
}
