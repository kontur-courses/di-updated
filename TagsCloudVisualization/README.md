# Облако слов

Слова в [words.txt](words.txt) по одному в строке. Чем чаще встречается слово, тем крупнее оно будет на картинке.

<img src="examples/cloud.png" alt="Облако слов на светлом фоне" width="49%"> <img src="examples/cloud.jpg" alt="Те же слова на тёмном фоне" width="49%">

При каждом запуске из Visual Studio программа перезаписывает `cloud.png` и `cloud.jpg` в папке [examples](examples).
В [appsettings.json](appsettings.json) можно изменить входной файл (`InputFile`) и настроить размер, шрифт и цвета каждой картинки (`Images`).
В `BoringWords` укажите скучные слова, например `["и", "в", "это"]`. Пустой массив отключает фильтрацию скучных слов.
