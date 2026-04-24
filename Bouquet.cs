using System;

namespace FlowerShop
{
    public class Bouquet : Product
    {
        private string wrappingType;
        private int flowerCount;

        public string WrappingType
        {
            get => wrappingType;
            set => wrappingType = value;
        }

        public int FlowerCount
        {
            get => flowerCount;
            set => flowerCount = value;
        }


        public Bouquet() : base()
        {
            wrappingType = "Стандартное";
            flowerCount = 1;
            inStock = true; 
        }

        public Bouquet(int bouquetId, string bouquetName, string wrapping, double productPrice, int count = 1)
            : base(bouquetId, bouquetName, productPrice)
        {
            wrappingType = wrapping;
            flowerCount = count;
            inStock = true;
        }

        public string AddFlower()
        {
            flowerCount++;
            price += 100;
            return $"Цветок добавлен в букет \"{name}\". Теперь в букете {flowerCount} цветов\nНовая цена: {price} руб.";
        }

        public string RemoveFlower()
        {
            if (flowerCount <= 0)
            {
                return "Ошибка: в букете нет цветов";
            }

            flowerCount--;
            price -= 100;
            return $"Цветок убран из букета \"{name}\". Теперь в букете {flowerCount} цветов\nНовая цена: {price} руб.";
        }

        public string ChangeWrapping(string newWrapping)
        {
            string oldWrapping = wrappingType;
            wrappingType = newWrapping;
            return $"Оформление букета \"{name}\" изменено с \"{oldWrapping}\" на \"{newWrapping}\"";
        }


        public override string DisplayInfo()
        {
            return $"{name} | Упаковка: {wrappingType} | Цветов: {flowerCount} | Цена: {price} руб.";
        }

        
        public override string Buy()
        {
            if (inStock)
            {
                inStock = false;
                return $"Букет \"{name}\" куплен!";
            }
            return $"Букет \"{name}\" отсутствует.";
        }

    }
}