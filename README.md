# OOP tapşırıqları: Order, Person, Student

C# (.NET 10) ilə yazılmış OOP tapşırıqları.

## Struktur

| Qovluq | Məzmun |
|---|---|
| `OopTask/Task1` | `Order` və ondan miras alan `OnlineOrder` |
| `OopTask/Task2` | `Person` və ondan miras alan `Student` (yoxlamalarla) |
| `OopTask/Task3` | `Student` (`Fullname`, `GroupNo`, `Age` yoxlamaları ilə) |
| `OopTask/Program.cs` | Hər üç taskın nümunə istifadəsi |

## Tapşırıqlar

1. **Order / OnlineOrder** - iki constructor, ümumi məbləğ, say artırma, `ToString` override, `out` parametri ilə qiymət dəyişmə (`diff`), çatdırılma haqqı (hər 5 km üçün 2 AZN) və `StringBuilder` ilə ətraflı çıxış.
2. **Person / Student** - Name (3-30 hərf), Surname (3-35 hərf) böyük hərflə başlamalıdır; Name, Surname və Age olmadan obyekt yaranmır. Student üçün Point (0-100) məcburidir.
3. **Student** - `GroupNo` bir böyük hərf və 3 rəqəm (məs. `P216`), `Fullname` "Ad Soyad" formatında.

## İşə salmaq

```bash
cd OopTask
dotnet run
```
