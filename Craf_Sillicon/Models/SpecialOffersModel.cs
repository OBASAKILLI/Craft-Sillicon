namespace Craf_Sillicon.Models;

public class SpecialOffersModel
{
    public bool CanSendGreetings { get; set; }
    public bool CanSendAssociateSpecialOffer { get; set; }
    public bool CanSendOurSpecialOffers { get; set; }
    public bool StatementOnline { get; set; }
    public bool MobileAlert { get; set; }

    public BehindTheSceneModel BehindTheScene { get; set; } = new();
}
