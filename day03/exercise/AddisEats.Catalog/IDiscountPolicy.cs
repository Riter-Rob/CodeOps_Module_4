namespace AddisEats.Catalog;

public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

public class TenPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public class FiftyEtbDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount >= 50m ? amount - 50m : 0m;
}

public class VipTwentyPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}
