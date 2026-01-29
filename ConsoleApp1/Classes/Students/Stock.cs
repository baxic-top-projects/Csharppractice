using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
namespace Program;

public class Stock
{
    // 1. Определяем делегат для обработчика события
    public delegate void PriceChangedHandler(decimal oldPrice, decimal newPrice);

    // 2. Объявляем событие этого типа
    public event PriceChangedHandler PriceChanged;

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set
        {
            if (_price == value) return;
            decimal oldPrice = _price;
            _price = value;
            // 3. Вызываем (генерируем) событие. Это можно сделать ТОЛЬКО внутри класса Stock.
            OnPriceChanged(oldPrice, _price);
        }
    }

    // Вспомогательный метод для вызова события
    protected virtual void OnPriceChanged(decimal oldPrice, decimal newPrice)
    {
        // Проверяем, есть ли подписчики, и уведомляем их
        PriceChanged?.Invoke(oldPrice, newPrice);
    }
}