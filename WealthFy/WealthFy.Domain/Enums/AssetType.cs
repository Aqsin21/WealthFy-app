
namespace WealthFy.Domain.Enums
{
    public enum AssetType:byte
    {
        // General
        Stock =1,
        Etf=2,
        Index =3,
        Forex=4,
        Bond=5,

        //Emtia, PreciosuMetal
        Commodity=10,
        PreciousMetal=11,

        // Crypto
        Crypto = 20,
        Nft = 21,
        DigitalAsset = 22,

        // Other
        RealEstate = 30,
        Alternative=99,


    }
}
