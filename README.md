# Трубицин Тимофей, ЛА4

# Лабораторная работа №5

# Общая структура приложения

Программа разделена на несколько логических частей для удобства работы с данными
1. Классы моделей в `Models.cs` описывают сущности `Film`, `Director` и `Genre`. Они содержат свойства, конструкторы и перегруженный метод `ToString()`
2. Класс `Database` выступает в роли самой базы данных. Внутри него хранятся три списка `List<T>`. Этот класс отвечает за чтение и запись Excel-файлов, а также за проверку связей между таблицами
3. Класс `DbQueries` содержит только статические методы с LINQ-запросами для выборки данных
4. Класс `Program` реализует консольное меню, принимает ввод пользователя через класс `Validator` и вызывает методы базы данных

Связи реализованы через проверку внешних ключей. В классе `Database` при добавлении или удалении элементов используются LINQ-методы `Any` и `FirstOrDefault` чтобы не допустить появления фильмов с несуществующими режиссерами или удаления режиссеров у которых еще есть фильмы

# Задание 1

## Задача 14

### Текст задачи

Чтение базы данных из excel файла. Элементами базы данных являются объекты классов согласно варианту. В классах должны присутствовать свойства, конструкторы, перегруженный метод `ToString`

### Алгоритм решения

1. Создать классы `Film`, `Director` и `Genre` с явными свойствами и конструкторами
2. Переопределить метод `ToString()` для красивого вывода объектов в консоль
3. Подключить библиотеку `NPOI` для работы с файлами Excel
4. В классе `Database` реализовать метод `Load(string path)` который открывает `FileStream` и создает книгу через `WorkbookFactory.Create`
5. Получить листы Фильмы, Режиссёры и Жанры через метод `GetSheet` и проверить что они не равны `null`
6. Написать вспомогательные методы `GetString`, `GetInt` и `GetDecimal`. Они проверяют `CellType` и безопасно извлекают данные из ячеек чтобы пустые строки или неверный формат не ломали программу
7. В цикле пройтись по всем строкам листа (`LastRowNum`) пропустить пустые строки и создать объекты наполняя их данными из ячеек

### Тестирование
<img width="463" height="1000" alt="image" src="https://github.com/user-attachments/assets/9b8ab0cb-1f8c-4c03-9327-382cac05e3db" />

# Задание 2

## Задача 14

### Текст задачи

Просмотр базы данных. Удаление элементов по ключу. Добавление элементов

### Алгоритм решения

1. Для просмотра реализовать метод который выводит все три списка в консоль через `foreach`
2. При добавлении фильма использовать `Any(f => f.Id == film.Id)` чтобы проверить уникальность первичного ключа
3. Проверить существование режиссера и жанра с помощью `Any()` по коллекциям `Directors` и `Genres`. Если их нет выбросить исключение
4. Реализовать массовое добавление через метод `AddFilmToAllFromCountry`. Найти всех режиссеров нужной страны через `Where` и `Select` вычислить максимальный ID через `Max()` и добавить каждому новый фильм с заданными параметрами
5. Для удаления по ID использовать метод `FirstOrDefault()`
6. Перед удалением режиссера или жанра проверить через `Any()` есть ли фильмы которые на них ссылаются. Если есть выбросить исключение чтобы не нарушить целостность данных
7. Для массового удаления использовать метод `DeleteFilmsByCountryAndYear`. Отфильтровать режиссеров по стране и удалить все их фильмы за указанный год

### Тестирование
<img width="412" height="735" alt="image" src="https://github.com/user-attachments/assets/79dd6d38-a047-4c28-ae8b-94294984feca" />

<img width="738" height="1015" alt="image" src="https://github.com/user-attachments/assets/29bf2a68-474b-4ea6-ab96-5477d1af99bc" />

<img width="416" height="1016" alt="image" src="https://github.com/user-attachments/assets/2e0e1b1d-8768-4658-982b-b769085732bf" />

<img width="373" height="1012" alt="image" src="https://github.com/user-attachments/assets/6568c9f2-f27f-49ba-a384-c5d2f5433b37" />

<img width="316" height="439" alt="image" src="https://github.com/user-attachments/assets/ac25c3c1-5224-4e9f-882a-8f5995a048dd" />

<img width="365" height="632" alt="image" src="https://github.com/user-attachments/assets/9f36d37b-2b4a-4a61-873a-07429888e2f3" />

<img width="359" height="356" alt="image" src="https://github.com/user-attachments/assets/794a8d75-fb83-4415-8b05-48d7bc94c519" />

<img width="331" height="355" alt="image" src="https://github.com/user-attachments/assets/cfeafede-99b0-4004-8abf-6a4933176953" />

<img width="355" height="438" alt="image" src="https://github.com/user-attachments/assets/df127213-8871-490c-9122-150d23e58143" />

<img width="327" height="392" alt="image" src="https://github.com/user-attachments/assets/6d77725f-eb78-4293-89d7-b475b5169ccb" />

<img width="370" height="367" alt="image" src="https://github.com/user-attachments/assets/37b83f27-c41a-444d-b939-683b22a89b39" />

<img width="333" height="415" alt="image" src="https://github.com/user-attachments/assets/ffb9a662-1946-453c-9987-b4bd4608c564" />

<img width="350" height="358" alt="image" src="https://github.com/user-attachments/assets/fa3c12f2-d8a6-4fc5-991a-5818215805c1" />

<img width="182" height="244" alt="image" src="https://github.com/user-attachments/assets/4756e59d-7e3b-4157-a0df-3844b1040e89" />

# Задание 3

## Задача 14

### Текст задачи

Реализация 4 запросов. 1 запрос с обращением к одной таблице. 1 запрос с обращением к двум таблицам. 2 запроса с обращением к трем таблицам. 2 запроса должны возвращать перечень, 2 запроса одно значение

### Алгоритм решения

В классе `DbQueries` реализованы 4 статических метода с использованием синтаксиса LINQ
1. `Query1` обращается к одной таблице `db.Films`. Отбирает фильмы где сборы больше бюджета и возвращает перечень строк
2. `Query2` обращается к двум таблицам. Соединяет `db.Films` и `db.Directors` через оператор `join`. Отбирает фильмы режиссеров из США и возвращает перечень строк
3. `Query3` обращается к трем таблицам. Соединяет `db.Films` `db.Directors` и `db.Genres`. Фильтрует исторические фильмы с 1920 по 1960 год с бюджетом меньше 500 000 долларов и считает долю советских фильмов в процентах. Возвращает одно значение типа `int`
4. `Query4` обращается к трем таблицам. Соединяет `db.Films` `db.Directors` и `db.Genres`. Отбирает фантастику режиссеров из США и считает средние сборы через метод `Average()`. Возвращает одно значение типа `decimal`

### Тестирование
<img width="903" height="1010" alt="image" src="https://github.com/user-attachments/assets/bf067a2f-5609-46ed-8df3-a6f71ef944db" />

<img width="564" height="949" alt="image" src="https://github.com/user-attachments/assets/2d98ef47-5b5f-44f0-b070-6b483a87b50c" />

<img width="788" height="1012" alt="image" src="https://github.com/user-attachments/assets/929d7efc-3b9e-489c-ac5e-1bad341f5b21" />

<img width="545" height="802" alt="image" src="https://github.com/user-attachments/assets/42e470ce-2023-4549-bd5d-dc8d8e9b29d4" />

<img width="743" height="246" alt="image" src="https://github.com/user-attachments/assets/6dff47fb-f03a-432f-9c7f-f2a7671fb8a3" />

<img width="383" height="246" alt="image" src="https://github.com/user-attachments/assets/ccae444b-4318-4530-803f-69b06b2a91aa" />

# Задание 4

## Задача 14

### Текст задачи

Сохранение изменений в excel файле

### Алгоритм решения

1. В классе `Database` реализовать метод `Save(string path)`
2. Создать новую книгу `HSSFWorkbook` для формата `.xls`
3. Создать три листа для фильмов режиссеров и жанров
4. Записать заголовки в нулевую строку каждого листа через `CreateRow` и `CreateCell`
5. В цикле `foreach` пройтись по всем спискам объектов и записать данные в ячейки через `SetCellValue` с приведением дробных чисел к `double`
6. Открыть `FileStream` на запись и сохранить книгу через `workbook.Write(stream)`

### Тестирование
<img width="230" height="215" alt="image" src="https://github.com/user-attachments/assets/435a42a4-bd47-4424-b353-1d22ce3e10e4" />

<img width="254" height="476" alt="image" src="https://github.com/user-attachments/assets/5ee248d9-f433-484e-a33d-1c9491903541" />

<img width="351" height="649" alt="image" src="https://github.com/user-attachments/assets/53661bdf-8e20-4d26-a79c-4d77cb6997ae" />
