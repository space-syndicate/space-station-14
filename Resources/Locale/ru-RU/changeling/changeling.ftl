# antag selection
roles-antag-changeling-name = Генокрад
roles-antag-changeling-objective = Используйте способность менять облик и мутации, чтобы скрываться среди членов экипажа и незаметно пожирать их.

# devour
changeling-devour-attempt-failed-cannot-devour = Мы не можем поглотить это!
changeling-devour-attempt-failed-already-devoured = Мы уже поглотили это тело!
changeling-devour-attempt-failed-devoured-recently = Это тело слишком изуродовано, его нельзя поглотить!
changeling-devour-attempt-failed-not-dead = Это тело ещё живо! Мы не можем его поглотить!
changeling-devour-attempt-failed-rotting = У этого трупа только гниющая биомасса.
changeling-devour-attempt-failed-protected = Биомасса этой жертвы защищена бронёй!
changeling-devour-attempt-failed-no-space = Мы превысили максимально допустимое количество личностей!

changeling-devour-begin-windup-self = Наша жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-windup-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть раскрывается с неземным голодом.
changeling-devour-begin-consume-self = Наша жуткая пасть глубоко впивается в жертву.
changeling-devour-begin-consume-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть глубоко впивается в жертву.
changeling-devour-consume-complete-self = { $slotsLeft ->
                    [1] Биомасса поглощена. Мы должны избавиться от личностей, чтобы поглотить больше.
                    *[other] Наша жуткая пасть скрывается. Биомасса поглощена.
                   }
changeling-devour-consume-complete-others = { CAPITALIZE(POSS-ADJ($user)) } жуткая пасть прячется.

changeling-devour-doafter-windup = [color=red]{ CAPITALIZE(POSS-ADJ($user)) } лицо раскрывается, готовясь пиршествовать![/color]
changeling-devour-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } вгрызается в плоть {$target}![/color]

# transformation
changeling-transform-attempt-self = Наши кости хрустят, мышцы рвутся, одна плоть превращается в другую.
changeling-transform-attempt-others = { CAPITALIZE(POSS-ADJ($user)) } кости хрустят, мышцы рвутся, тело превращается в другое.

changeling-transform-doafter = [color=red]{ CAPITALIZE(POSS-ADJ($user)) } кожа плавится, принимая иную форму.[/color]

# transformation BUI
changeling-transform-bui-select-entity = { $entity }
changeling-transform-bui-drop-identity-menu = Избавиться от поглощённой личности.
changeling-transform-bui-drop-identity-entity = Избавиться от { $entity }
changeling-transform-bui-drop-identity-entity-popup = Мы избавились от личности { $entity }.
changeling-transform-bui-drop-identity-cannot-drop = Мы не можем избавиться от текущей личности.

# voice mimicry
changeling-voice-mimic-window-title = Подражание голоса

# flesh clothing
changeling-flesh-clothing-removed-popop = { CAPITALIZE(THE($item)) } распадается на мясистые куски!
changeling-flesh-clothing-examine-wearer = [color=crimson]Этот предмет замаскированная часть вашего тела. Он исчезнет, если вы его снимете![/color]
changeling-flesh-clothing-alert-name = Одежда из плоти
changeling-flesh-clothing-alert-desc = Нажмите, чтобы переключить имитацию одежды.

# biodegrade
changeling-biodegrade-used-popup = { CAPITALIZE(THE($user)) } извергает кислоту на { POSS-ADJ($user) } { $restraint }!
changeling-biodegrade-used-popup-self = Мы извергаем кислоту на { $restraint }!

# last resort
changeling-takeover-not-dead = Это тело не мертво! Мы не можем заразить его.
changeling-takeover-is-changeling = Это тело отвергает наши попытки завладеть им!
changeling-takeover-start-others = { CAPITALIZE(THE($user)) } начинает залезать в тело!
changeling-takeover-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } залезает в { $target }![/color]

# stings
changeling-sting-success = Мы незаметно жалим { THE($target) }!
changeling-sting-hemotoxin = Вы чувствуете острую боль в груди!

# mindshield
changeling-fake-mindshield-enabled = Мы излучаем сигналы, имитирующие защиту разума.
changeling-fake-mindshield-disabled = Мы прекращаем излучать сигналы, имитирующие защиту разума.

# chemicals
changeling-not-enough-chemicals = У нас недостаточно химикатов.

# fleshtomb
changeling-fleshtomb-not-dead = Мы не можем заточить живое в кокон плоти.

# rapid recovery
changeling-rapid-recovery-dead = Мы недостаточно сильны.
changeling-rapid-recovery-in-horror-form = Наша форма уже восстанавливается.

# adaptive camouflage
changeling-adaptive-camouflage-in-horror-form = Нам нет необходимости прятаться!

# other
changeling-action-fail-generic = Мы не можем сделать это прямо сейчас.
changeling-action-fail-on-fire = Мы не можем этого сделать пока горим!
changeling-paused-map-name = Карта хранения личностей генокрада
changeling-cocoon-success = Мы заключили { THE($target) } в кокон из плоти.
changeling-cocoon-doafter = [color=red]{ CAPITALIZE(SUBJECT($user)) } покрывает { THE($target) } массой плоти![/color]
changeling-rapid-recovery-doafter = [color=red]{ CAPITALIZE(POSS-ADJ($user)) } плоть корчится и содрогается![/color]

# horror transformation
changeling-horror-alert-time-name = Оставшееся время
changeling-horror-alert-time-desc = Когда этот счётчик достигнет 0, наши силы будут исчерпаны.
changeling-horror-force-transform-self = Наша энергия иссякла, мы больше не можем поддерживать эту форму.
changeling-horror-force-transform-others = { CAPITALIZE(POSS-ADJ($user)) } плоть стремительно съёживается и отмирает.
changeling-horror-transform-fail = У нас недостаточно сохранённого ДНК, чтобы раскрыть нас.
