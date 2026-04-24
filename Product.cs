using System;

namespace FlowerShop
{
    public abstract class Product
    {
        protected int id;
        protected bool inStock;
        protected double price;
        protected string name;

        public int Id
        {
            get => id;
            set => id = value;
        }

        public bool InStock
        {
            get => inStock;
            set => inStock = value;
        }

        public double Price
        {
            get => price;
            set => price = value;
        }

        public string Name
        {
            get => name;
            set => name = value;
        }

        protected Product()
        {
            id = 0;
            inStock = false;
            price = 0.0;
            name = "Неизвестно";
        }

        protected Product(int productId, string productName, double productPrice)
        {
            id = productId;
            name = productName;
            price = productPrice;
            inStock = false;
        }

        public virtual void AddToStock()
        {
            inStock = true;
        }

        public virtual void RemoveFromStock()
        {
            inStock = false;
        }

        public virtual string DisplayInfo()
        {
            return $"Название: {name}\nID: {id}\nЦена: {price} руб.";
        }


        public virtual string Buy()
        {
            if (inStock)
            {
                inStock = false;
                return $"Товар \"{name}\" куплен! Спасибо за покупку.";
            }
            else
            {
                return $"Товар \"{name}\" отсутствует на складе.";
            }
        }

    }
}