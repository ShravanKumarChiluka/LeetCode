public class Cashier {
    private readonly int _n;
    private readonly int _discount;
    private readonly Dictionary<int, int> _priceMap;
    private int _customerCount;

    public Cashier(int n, int discount, int[] products, int[] prices) {
        _n = n;
        _discount = discount;
        _customerCount = 0;
        _priceMap = new Dictionary<int, int>(products.Length);

        for (int i = 0; i < products.Length; i++) {
            _priceMap[products[i]] = prices[i];
        }
    }
    
    public double GetBill(int[] product, int[] amount) {
        _customerCount++;
        double total = 0;

        for (int i = 0; i < product.Length; i++) {
            total += _priceMap[product[i]] * amount[i];
        }

        if (_customerCount % _n == 0) {
            total *= (100.0 - _discount) / 100.0;
        }

        return total;
    }
}
