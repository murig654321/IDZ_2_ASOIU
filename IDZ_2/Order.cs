class Order
{
    public int Id { get; set; }
    public int ShopId { get; set; }
    public string ProductName { get; set; }
    private int _amounts;

    public int Amounts     
    {
        get => _amounts;   
        set                
        {
            if (value < 0) 
                throw new ArgumentException("Стоимость заказа не может быть отрицательной");
            _amounts = value; 
        }
    }

    public Order(int id, int shopid, string name, int amounts)
    {
        Id = id;
        ShopId = shopid;
        ProductName = name;
        Amounts = amounts;
    }
    public Order() : this(0, 0, "shop", 0) { }
    public override string ToString()
        => $"[{Id}] {ProductName}, магазин #{ShopId}, стоимость: {Amounts}";
}