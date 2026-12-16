// Значок для товара, если у него не задано изображение.
using GearFlow.Models;

namespace GearFlow.ViewModels;

public static class ProductEmoji
{
    public static string For(Product product) => product.Name switch
    {
        "Lenovo IdeaPad 3" or "Acer Aspire 5" or "HP Pavilion 15" or
        "Lenovo Legion 5" or "ASUS Zenbook 14 OLED" or "Dell Inspiron 14" => "💻",
        "Samsung Galaxy A54" or "Xiaomi Redmi Note 12" or "Google Pixel 8" or
        "iPhone 15" or "Xiaomi Redmi Note 13 Pro" or "Samsung Galaxy S24" or
        "OnePlus 12R" or "Motorola Edge 50 Fusion" => "📱",
        "HyperX Cloud II" or "Sony WH-CH520" or "Logitech G435 Lightspeed" or
        "JBL Tune 720BT" or "Sony WH-1000XM5" or "Apple AirPods 4" or
        "Razer BlackShark V2 X" => "🎧",
        "Кабель USB-C 2м" => "🔌",
        "Чохол для Xiaomi" => "📱",
        "Logitech MX Master 3S" => "🖱️",
        "Kingston NV2 1TB" => "💾",
        "HyperX Alloy Core RGB" => "⌨️",
        "Anker 735 Charger" => "🔋",
        "TP-Link Archer AX55" => "📶",
        "UGREEN USB-C Hub 6-in-1" => "🔗",
        _ => product.Category?.Name switch
        {
            "Ноутбуки" => "💻",
            "Смартфони" => "📱",
            "Навушники" => "🎧",
            _ => "📦"
        }
    };
}
