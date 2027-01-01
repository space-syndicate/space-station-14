guidebook-window-title = Руководство
guidebook-placeholder-text = Выберите запись.
guidebook-placeholder-text-2 = Если вы новичок, то начните с записи "Новичок? Вам сюда!".
guidebook-filter-placeholder-text = Фильтр
guidebook-toc-header = Таблица содержимого
guidebook-history-back = ◀
guidebook-history-back-tooltip = Назад
guidebook-history-forward = ▶
guidebook-history-forward-tooltip = Вперёд

guidebook-parser-error = Parser Error
guidebook-error-message = Error Message

guidebook-monkey-unspin = Отперевернуть обезьяну
guidebook-monkey-disco = Диско обезьяна

guidebook-nested-effect-description =
    {$chance ->
        [1] { $effect }
        *[other] Имеет { NATURALPERCENT($chance, 2) } шанс { $effect }
    }{ $conditionCount ->
        [0] .
        *[other] {" "}когда { $conditions }.
    }
