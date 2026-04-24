using System;

namespace FlowerShop
{
    public class Flower : Product
    {
        private string color;
        private string season;

        public string Color
        {
            get => color;
            set => color = value;
        }

        public string Season
        {
            get => season;
            set => season = value;
        }


        public Flower() : base()
        {
            color = "Неизвестно";
            season = "Всесезонный";
            inStock = true; 
        }

        public Flower(int flowerId, string flowerName, string flowerColor, double productPrice)
            : base(flowerId, flowerName, productPrice)
        {
            color = flowerColor;
            season = "Всесезонный";
            inStock = true;
        }

        public string Fertilize()
        {
            return $"Цветок \"{name}\" (ID: {id}) удобрен";
        }

        public string Water()
        {
            return $"Цветок \"{name}\" (ID: {id}) полит";
        }

        public string SetSeason(string newSeason)
        {
            season = newSeason;
            return $"Для цветка \"{name}\" (ID: {id}) установлен сезон: {newSeason}";
        }

     
        public override string DisplayInfo()
        {
            return $"{name} | Цвет: {color} | Цена: {price} руб.";
        }

        public override string Buy()
        {
            if (inStock)
            {
                inStock = false;
                return $"Цветок \"{name}\" куплен!";
            }
            return $"Цветок \"{name}\" отсутствует.";
        }

    }
}