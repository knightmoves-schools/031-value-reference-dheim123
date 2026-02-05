namespace knightmoves;

public class Account {
    public static int OriginalTaxRate = 10;
    public static int[] CurrentLedger = {10, 20, 30, 40, 50};

    public int NewTaxRate = OriginalTaxRate;
    public int CopyLedger = CurrentLedger;

    public string UpdateLedger(int correction){
        CurrentLedger[0] = 5;
        return CurrentLedger;
    }

    public string AdjustTaxRate(int taxRate){
        NewTaxRate = taxRate;
        return NewTaxRate;
    }
}


