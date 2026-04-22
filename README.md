## версия SDK
.NET SDK 8.0


## сборка проекта

## 1.в корне проекта прописать:
cmake -B build -G "Visual Studio 17 2022"

## 2.собрать:
cmake --build build --config Release

## 3.запуск
после сборки: bin/Release/net8.0-windows/PokerLogViewer.exe
или через VS: build/PokerLogViewer.sln

## требования
Win 10/11 x64
VS 2019 или 2022
CMake 3.27+


# по поводу подхода работы с потоками
cканирование файлов в отдельном потоке, чтобы интерфейс не ложился во время работы

wpf не позволяет напрямую менять интерфейс из другого потока, все обновления данных передаются в главный поток через dispatcher

в принципе благодаря этому ничего не падает при обновлении во время сканирования и работает стабильно 



## данные по которым проверял
[
  {
    "HandID": 1001,
    "TableName": "Berlin #01",
    "Players": [ "Jack", "Henry", "Daniel" ],
    "Winners": [ "Jack" ],
    "WinAmount": "1 000,00$"
  },
  {
    "HandID": 1002,
    "TableName": "Berlin #01",
    "Players": [ "Anna", "Mike", "John" ],
    "Winners": [ "Mike" ],
    "WinAmount": "500,00$"
  }
]

[
  {
    "HandID": 2001,
    "TableName": "Berlin #02",
    "Players": [ "Alex", "Bob", "Chris" ],
    "Winners": [ "Chris" ],
    "WinAmount": "750,00$"
  },
  {
    "HandID": 2002,
    "TableName": "Berlin #02",
    "Players": [ "David", "Eli", "Frank" ],
    "Winners": [ "Eli", "Frank" ],
    "WinAmount": "1 200,00$"
  }
]

[
  {
    "HandID": 3001,
    "TableName": "London #01",
    "Players": [ "Tom", "Jerry", "Spike" ],
    "Winners": [ "Tom" ],
    "WinAmount": "300,00$"
  },
  {
    "HandID": 3002,
    "TableName": "London #01",
    "Players": [ "Max", "Leo", "Nina" ],
    "Winners": [ "Nina" ],
    "WinAmount": "900,00$"
  },
  {
    "HandID": 3003,
    "TableName": "London #01",
    "Players": [ "Oleg", "Ivan", "Pavel" ],
    "Winners": [ "Oleg", "Pavel" ],
    "WinAmount": "1 500,00$"
  }
]