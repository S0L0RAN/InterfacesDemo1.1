# InterfacesDemo (Minimal)

Учебный проект на C#, демонстрирующий работу с **интерфейсами**.  
Это **минимальная версия** проекта — максимально близкая к исходному примеру, с простым выводом без имен.

---

## 📂 Структура проекта

```
InterfacesDemo
│
├── Interfaces
│   ├── IAnimal.cs
│   ├── IPrey.cs
│   └── IPredator.cs
│
├── Models
│   ├── Cat.cs
│   └── Fish.cs
│
└── Program.cs
```

---

## 📌 Описание файлов

### 📁 Interfaces
- **IAnimal.cs** — базовый интерфейс с именем.
- **IPrey.cs** — интерфейс для жертв, содержит `FleeSpeed` и метод `Flee()`.
- **IPredator.cs** — интерфейс для хищников, содержит `AttackSpeed` и метод `Attack()`.

### 📁 Models
- **Cat.cs** — минимальный класс кошки. Реализует `IPredator`, выводит общие строки (`Caught prey`, `Prey escaped`, `Cat purred`).  
- **Fish.cs** — класс рыбы, реализует и `IPrey`, и `IPredator`. Может и убегать, и атаковать.

### 📄 Program.cs
Пример запуска с созданием кота и рыбы.

---

## ▶️ Запуск
1. Открыть проект в **Visual Studio** или Rider.  
2. Собрать как **Console App**.  
3. Запустить и увидеть результат в консоли.

---

## 📌 Пример вывода
```
=== Minimal Interfaces Demo ===

Cat purred
Caught prey
Fish is fleeing!
Fish attacked another fish!
```
