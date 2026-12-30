# UI_DESIGN: правила дизайна OpenCase

Стиль «Holo Frame»: тёмная «витрина», один тёплый акцент, свет как главный инструмент. Эталон токенов: `Assets/Game/Shared/Content/Configs/UiTheme.asset` (класс `Shared.UI.Theme.UiTheme`). Цвета, шрифты, спрайты, размеры и тайминги берём из него, в префабах не придумываем свои. Холст 1920x1080 (CanvasScaler ScaleWithScreenSize, match 0.5).

## 0. Характер и громкость
Навигация (хаб, табы, фильтры, списки) спокойная и тёмная, света почти нет. Вещи и геймплей (карточки, ленты, выигрыш) светятся, и сила света растёт с ценностью. Один язык везде: вещь = рамка цвета редкости, действие = акцентная (оранжевая) кнопка.

Громкость выводится из `Rarity` в одном месте: `SkinCardLoudness` в `SkinCardData.Loudness`, таблица `_rarityLoudness` в `SkinsUIContextDataConfig.asset` (пороги в конфиге, не в коде).
| Уровень | Редкости | Карточка в сетке | Выигрыш (`SkinReveal`) |
|---|---|---|---|
| Quiet | Consumer, Industrial, Mil-Spec | рамка + пол, статично | карта влетает лицом, без света |
| Medium | Restricted, Classified | рамка + пол, пол дышит (`PulseGlow`) | + вспышка ореола и послесвечение, мягкий столб-эллипс, кольцо |
| Loud | Covert, RareSpecial | то же | + лёгкая вспышка экрана, тонкие лучи в два слоя, искры разлетаются (четверть золотые) |
Отделка StatTrak/Souvenir работает независимо от уровня.

## 1. Токены
Значения из `UiTheme.asset`.
| Токен | Hex | Применение |
|---|---|---|
| Background | #0A0C11 | фон экрана, сайдбар, пустые слоты |
| Surface | #13161E | карточки, панели, верхняя панель, плашки LIVE DROPS |
| SurfaceRaised | #1B1F2A | hover, пилюли, чипы износа, вложенные блоки |
| Stroke | #252A36 | обводки 1-2px, разделители |
| StrokeStrong | #333948 | обводка ghost-кнопок, пунктир пустых слотов |
| TextPrimary | #F2F4F8 | основной текст |
| TextMuted | #8B93A5 | вторичный текст, неактивные табы |
| TextFaint | #5B6273 | текст и иконки неактивной кнопки, маркеры пустых слотов |
| Accent | #FF8A1F | CTA, активный таб, цены, фокус |
| AccentLight | #FFB547 | верх градиента, hover акцента |
| AccentInk | #140A02 | текст и иконка на Accent/AccentLight |
| Success | #33C47A | продажа, рост (hover #5CD095 = +20% белого) |
| SuccessInk | #04170C | текст на заливке Success |
| Danger | #F0485A | падение, ошибки, удаление (hover #F36D7B) |
| DangerInk | #1A0508 | текст на заливке Danger |
| DisabledFill | #1B1F2A | заливка неактивной CTA |
| Overlay | #040508 @ 0.82 | подложка попапа |
| Scrim | #000000 @ 0.35 | тёмная подложка мелкого элемента поверх цветного фона (пилюля цены `CaseView`) |
| StatTrak | #CF6A32 | чип «ST™», перелив «Сканер» |
| Souvenir | #FFD700 | чип SOUVENIR, перелив «Искры» |

Размеры и тайминги в том же ассете: `_spacingSmall/Medium/Large` 16/24/32, `_buttonHeight` 72, `_buttonSecondaryHeight` 64, `_chipHeight` 28, `_minTouchSize` 64, `_rarityStripThickness` 4, `_fastDuration` 0.12, `_baseDuration` 0.25, `_counterDuration` 0.4, `_winPunchScale` 1.12, `_winPunchDuration` 0.35, `_screenFlashAlpha` 0.025, `_screenFlashDuration` 0.4.

Цвета редкости живут в `SkinsUIContextDataConfig` (`RarityVisual`). Цвет редкости разрешён: рамка карточки, внутренний свет, пол, столб/лучи ревила, заголовок ревила («COVERT DROP»). Обычный текст цветом редкости не красим.

Проект в **Gamma** color space (`PlayerSettings.colorSpace`): UI блендится в sRGB, как браузер, поэтому альфа из HTML-рефа = альфа в Unity, подгонять по пикселям не нужно. Не возвращай Linear: все альфы ниже заданы под Gamma. Значения (совпадают с рефом `ui-colors` A · Graphite, ≤ 2/255 по пикселям): Overlay 0.82 (фон попапов и `PopupAppear._backdropAlpha`), фон `SkinReveal` чёрный 0.6; `CaseView` свечение 0.16 (hover то же, меняется только рамка 0.7), без ореола подиума; кромка верхней панели `AccentEdge` Accent 0.05 → 0, 24px над нижней обводкой 2px; `SkinCard._innerLightAlpha` 0.22 (Linear `UiGradient` на `RoundedRect16`, сверху вниз на 62% высоты), `_floorAlpha` 0.45 (радиальный эллипс 64% ширины × 22px), пульс пола громких карточек 0.3–0.6; `OthersDropItem._rarityGlowAlpha` 0.3 (эллипс 163×101, центр на 39px от верха), `PlayerBand` 0.2 → 0.05. Эффекты без рефа пересчитаны из прежних Linear-значений с тем же видом: `ScreenFlash._peakAlpha` 0.14, вспышка ревила 0.23, лучи 0.41, столб 0.37, ореол карты ревила заряд 0.72 / 0.87, послесвечение 0.34 / 0.45 (Medium / Loud), ореол кейса в спине 0.44, пульс CONFIRM 0.25–0.43, свечение монеты кликера 0.55–0.78, точка LIVE 0.38–0.92, внутренний свет плашек `SkinCardSlot`/`Tile`/`Row` 0.29.

Все канвасы с `Vertex Color Always In Gamma Space` = on (в Gamma не влияет, оставлено для единообразия на случай возврата в Linear).

Роли кнопок: CTA — градиент AccentLight → Accent, текст и иконка AccentInk; неактивная CTA — `ButtonFeedback._disabledTints` (`ButtonDisabledTint`: Visual → DisabledFill, градиент → прозрачный, текст и иконка → TextFaint), `_disabledAlpha` 1 (без полупрозрачности). SELL — заливка Success, текст SuccessInk, hover #5CD095. Мягкие действия без обводки: SELL в ленте спина заливка #18322D (Success 16% поверх Surface, hover #1B4034), текст Success; CLEAR SAVE заливка #2E1C25 (Danger 12% поверх Surface, hover #3F202A), текст Danger; подтверждение удаления — заливка Danger, текст DangerInk. Ghost (BACK, CLOSE, CANCEL, KEEP, CLEAR) — обводка StrokeStrong. Пустой слот (апгрейд, контракт) — заливка Background, пунктир StrokeStrong, маркер TextFaint. Hover цветной заливки = токен + 20% белого.

## 2. Типографика и касания
Шрифт Rubik (SIL OFL 1.1, latin + cyrillic): `Shared/Content/Fonts/Rubik/` (TTF, `OFL.txt`, `SOURCE.md`, TMP dynamic `RubikMedium SDF` / `RubikBold SDF`). Старые DIN и LiberationSans не использовать. Глиф ★ в Rubik отсутствует (не ставь его в тексты).
| Роль | Шрифт | Размер (`UiTheme`) | Прочее |
|---|---|---|---|
| H1 | Bold | 48 (`_heading1Size`) | UPPERCASE, spacing 2 |
| H2 | Bold | 34 (`_heading2Size`) | UPPERCASE |
| Body | Medium | 26 (`_bodySize`) | |
| Caption / лейбл | Medium | 20 (`_captionSize`) | UPPERCASE, spacing 2 |
| Number / цена | Bold | 28 (`_numberSize`), на карточке Small 24 | Accent |
| Имя / цена ревила | Bold | 40 / 44 (`_revealNameSize`, `_revealPriceSize`) | |

Жёсткого минимума размера текста нет: размер выбирается по контексту. Токены выше — база для обычных экранов; плотные второстепенные блоки (лента LIVE DROPS, подписи в списках) могут быть мельче, если текст читается на скриншоте 1920x1080. Для масштабированных карточек смотри эффективный размер `fontSize × scale` (ревил при N = 5 ставит карточкам масштаб `SkinRevealConfig._cardScalesByCount`, поэтому тексты ревила имеют свои размеры). Цена не должна обрезаться (автосайз или многоточие).

Касания: кнопки основная 72, вторичная 64, минимальная зона 64x64 (корень кнопки может быть больше визуала). В портрете холст мельче на экране, минимумы больше: §8.3. Чипы (износ, ST, SOUVENIR): высота 28, текст 20 Bold; ST: фон `StatTrak`, текст белый, «ST™»; Souvenir: фон `Souvenir`, текст тёмный, «SOUVENIR»; износ: SurfaceRaised, полное имя (`_wearNames` в `SkinsUIContextDataConfig`), только в попапе скина.

## 3. Формы и спрайты
`Shared/Content/Textures/UI/Generated/` создаёт `Tools/UI/Generate Sprites` (`Shared.Editor.UI.UiSpriteGenerator`, детерминированный, лицензия проекта; белые, красятся через `Image.color`):
- Sliced: RoundedRect12 (кнопки, чипы, плитки), RoundedRect16 (карточки), RoundedRect24 (попапы), Pill (полностью скруглённый), RoundedOutline16 (2px обводка), CardFrame16 (рамка карточки с диагональным градиентом яркости; `CardFrameSheen16` блик рамки).
- Свет и эффекты: CardInnerLight (верхний свет), Floor (пол под предметом), LightBeam (столб), GlassGlare (два диагональных блика стекла витрины, Simple, без border), Rays (30 тонких лучей) и RaysWide (16 широких), CardGlow (9-slice ореол карточки ревила: рамка 2 px + мягкий ореол наружу; форма скруглённого прямоугольника, поэтому спрайт, а не `UiGradient`), SoftDot (мягкая точка-частица искр), Shockwave (кольцо), RingThin (тонкое кольцо ревила 1.5 px), Ring (дуга спиннера без четверти, только для `LoadingIndicator`), RingClosed (замкнутое кольцо: дорожка и заливка прогресса), Scanlines (Tiled) и ScanBar (развёртка ST), Sparkle (искра Souvenir), DashedOutline16 (Tiled, пунктир пустого слота), VerticalGradient, Circle, SoftGlow.
- `SoftGlow` не используем как пятно за иконкой (выглядит дёшево): свет карточки строится из внутреннего света (Linear `UiGradient`) + пола (Radial `UiGradient`) + CardFrame16. SoftGlow остался у маркера ленты и live-точки. Свечение цвета редкости за иконкой в `OthersDropItem` (`RarityGlow`, `_rarityGlowAlpha` 0.3) — радиальный `UiGradient` без спрайта, альфа прямо из рефа.
- Дроп игрока в LIVE DROPS (`OthersDropItem`, вариант B2): Accent-полоса 4px справа, внизу заливка `PlayerBand` высотой 44 (над тегом зазор ~5px, текст не упирается в край): один Image (Square, Accent) + `UiGradient` Linear α 0.2 → 0.05 слева направо (как в HTML-рефе). Тег «YOUR DROP» Accent + «·» TextMuted в `WeaponRow` (HorizontalLayoutGroup, spacing 4) перед оружием, у оружия `LayoutElement.flexibleWidth` и многоточие. Заливку не кладём на свечение редкости: акцентный тон смешивается с Covert/Rare Special.
- Градиенты (полосы, подложки, глоу) новыми спрайтами не делаем: `UiGradient` (§6). Linear красит вершины (материал UI/Default, батчится со всем UI, работает на любом спрайте, тинт `Image.color` сохраняется). Radial: Image без спрайта + материал `Shared/Content/Shaders/UiRadialGradient.mat`, альфа 1 − расстояние до центра эллипса `_center`/`_radius` (линейный спад, как `radial-gradient` в CSS), цвет из `Image.color` × `_startColor`. Старые спрайты `VerticalGradient`, `SoftGlow`, `CardInnerLight`, `Floor` остаются, пока на них есть ссылки; при правке места переводи на `UiGradient`.
- Затухание ленты по краям (`HorizontalSkinsSlotMachine`: `FadeLeft`/`FadeLeftInner`, `FadeRightInner`/`FadeRight`) растянуто по высоте ленты и занимает 14% её ширины, как маска в рефе. Каждая сторона — два Image цвета Background с `UiGradient` Linear (α 1 → 0.5 и 0.5 → 0), вместе это линейная маска рефа.
- Все спрайты FullRect (не Tight): иначе 9-slice в атласе ломается. Растянутый `Simple` спрайт, у которого содержимое касается края, должен быть не уже 64-128px (иначе в атласе билинейка цепляет прозрачный padding); так `VerticalGradient` 128x128.

Сетка 8px, отступы 16/24/32. Теней нет. Радиусы: кнопки/чипы 12, карточки 16, попапы 24. Хаб: у верхней панели над кромкой Stroke лёгкий акцентный градиент `AccentEdge` (VerticalGradient, Accent alpha 0.05).

### 3.1. 9-slice без искажений
Правило: для Sliced-спрайта с бордером `b` и множителем `m` (`Image.pixelsPerUnitMultiplier`) минимальная сторона Image >= `2b / m`; иначе углы сплющиваются. Исправление: поднять `m` (для Pill высотой h: `m = 64 / h`; считает `Shared.Tools.UI.SlicedSpriteMath.GetMinimumMultiplier`, `RoundUpMultiplier`), либо взять спрайт с меньшим бордером.
- Тонкие полосы (<=8px: акцентные полосы, скроллбар, индикатор таба, игла, указатель ленты): либо Pill с поднятым множителем через `SlicedSpriteMath`, либо `UI/Template/Square`/`Circle` (оставлены как fallback, в атлас не входят).
- Проверка: меню `Tools/UI/Validate Sliced Images` (`SlicedImagesValidator`: раскладывает каждый префаб из `Assets/Game` в preview-сцене на холсте 1920x1080 и на портретном 720x1560, считает размер Image) и тест `Shared.Editor.Tests.EditMode.SlicedImagesTests` (`AllUiPrefabs_HaveNoDistortedSlicedImages`, падает при нарушении). Тест обязан быть зелёным.
- Известные пределы валидатора: Image нулевого размера на момент замера (stretch-якоря без размера родителя) и размер, который задаётся только в рантайме (бегунок скроллбара, заливка слайдера), пропускаются, чтобы не давать ложных срабатываний; размеры замерены на превью 1920x1080 и 720x1560. Такие Image проверяй скриншотом.

### 3.2. Атласы UI
UI-спрайты пакует `Tools/Sprite Atlases/Rebuild` (правила в `Shared/Editor/Content/SpriteAtlasesConfig.asset`): `UI_Shared` (`Shared/Content/Textures/UI`, кроме папок `Design` и `Template`; `Shared/Content/Atlases/UI_Shared.spriteatlasv2`) и `UI_Clicker` (`Features/Clicker/Content/Atlases`). Режим «Include in Build», не Addressables (`_registerInAddressables` = 0): UI-спрайты ссылаются только из Resources/`ProjectContext`, и в Addressables текстура атласа попала бы в билд дважды. Правило: атлас, спрайты которого ссылаются из Resources или сцен Build Settings, не регистрируется в Addressables. Атлас DXT5 без crunch (на градиентах crunch даёт полосы), Tight Packing и Rotation выключены. Исходники UI-спрайтов `_uncompressedSprites`, чтобы не жать дважды. Новый UI-спрайт в существующей папке попадает в атлас сам; после правок запусти Rebuild.

## 4. Иконки и лицензии
`Shared/Content/Textures/UI/Icons/`: `icon_coin`, `icon_box`, `icon_grid`, `icon_close`, `icon_check`, `icon_tap`, `icon_upgrade`, `icon_contract`, `icon_refresh`, `icon_showcase`, `icon_showcase_place`, `icon_arrow_up`, `icon_gear` (128px, белые на прозрачном, генерируются процедурно, лицензия проекта), `icon_case` (старый ассет). Реестр: `Icons/LICENSES.md`. Сторонние ассеты только с лицензией OFL / CC0 / MIT / ISC / Apache-2.0: файл лицензии рядом, источник записать в `LICENSES.md`/`SOURCE.md`. Свой UI-шейдер один: `OpenCase/UI/RadialGradient` (`Shared/Content/Shaders`, копия UI/Default по stencil/`_ClipRect`/`UNITY_UI_CLIP_RECT`/`UNITY_UI_ALPHACLIP`, работает под `Mask` и `RectMask2D`, WebGL). В билд попадает через материал `UiRadialGradient.mat` в префабах, не через `Shader.Find`. Материал общий на все радиальные градиенты: свои материалы на Image и per-instance свойства не заводим (ломают батчинг), параметры идут через вершинные данные (`UiGradient` пишет смещение в UV0, доп. каналы канваса не нужны). Остальное: спрайты, `Image.color`, маски и DOTween.

## 5. Компоненты и шаблоны
`Shared/Content/Prefabs/Templates/`:
- `Button`: основная, 240x72, фон Accent + дочерний `Gradient` (VerticalGradient, AccentLight) под `Mask` на Visual, текст 26, иконка и подпись цвета Background.
- `ButtonGhost`: вторичная, 240x64, текст 26, RoundedOutline16 Stroke -> Accent 60%, текст TextPrimary.
- `Currency`: цена, Rubik Bold 28 Accent, высота 36 (`TextedCurrencyView`, форматирует `NumberCounterFormatter.FormatMoney`: "1234.50 $", InvariantCulture).

- `LoadingIndicator` (`Shared.UI`): единственный индикатор загрузки в проекте, своих спиннеров в фичах не заводим. Кольцо `Ring` (Accent из `UiTheme`) вращается DOTween и появляется через `ContentLoadingConfig.ShowDelay` (0.1 с), быстрые загрузки не мигают. Задержка, скорость вращения и размер кольца относительно картинки лежат только в `Shared/Content/Configs/ContentLoadingConfig.asset`; сам компонент показывает `AsyncImage`, напрямую его не вызываем.
- Любой спрайт контента из Addressables (иконки скинов и кейсов) показывается через `AsyncImage` (`Shared.ContentLoading`). Добавить в префаб вью: на объект с `Image` повесить `AsyncImage`, в `_image` указать этот `Image`; внутрь положить дочерний префаб `Templates/LoadingIndicator` (растянут на весь родитель, в корне `Image` вью, чтобы кольцо было по центру картинки) и указать его в `_indicator`. Презентер вызывает `asyncImage.Bind(new ContentImageSource(loader, reference))` и `Clear()`; `Image` без спрайта выключен до загрузки. Повторное включение (возврат из пула) грузит прежнюю привязку только в `LateUpdate` того же кадра, поэтому `Bind`/`Clear`, вызванные сразу после `SetActive(true)`, прежний контент не загружают.


Единый паттерн кнопки, карточки и таба: на корне лежат `Button` (transition None), прозрачный raycast `Image` (alpha 0, raycastTarget включён) и `ButtonFeedback`. Вся графика в дочернем `Visual`; он же `Button.targetGraphic` (его `Image` с raycastTarget выключен) и `ButtonFeedback._target` (`_colorTarget` = Visual или вложенный Outline). Масштаб при hover/press меняет только `Visual`, а зона клика (корень) не сжимается, поэтому нет дребезга на краю. Корень остаётся для layout, `SetActive` и `StaggeredAppear`. Ссылки презентеров (`GameHubPanel._casesButton`, `CaseView._openButton` и т.п.) указывают на `Button` корня.

**Один вид выключенной CTA.** Недоступная кнопка (OPEN кейса без денег, UPGRADE без выбора, SIGN и т.п.) выглядит одинаково: `ButtonFeedback` опрашивает `Selectable.interactable` и ставит `CanvasGroup` (`_disabledGroup`, на `Visual`) в `_disabledAlpha` 0.4. Transition у `Button` остаётся None, ColorTint на кнопках не используем (градиент-ребёнок `Button`-шаблона им не затемняется). Своих «серых» спрайтов и цветов для disabled не заводим (множитель апгрейда, OPEN кейса без денег или во время спина, MAX и обновление целей: `_disabledGroup` на их `Visual`). Сегмент x1–x5 спина кейса (`CaseSpinSubPanel/ActionsBar/CountSelector`) — одна капсула, поэтому гасится целиком: `CanvasGroup` сегмента в `_countSelectorDisabledAlpha` 0.4, у самих пунктов `_disabledGroup` пустой. Капсула: RoundedRect16 Surface с ×16/14 (радиус 14), сверху RoundedOutline16 Stroke, padding 4, высота 72. Пункты 72×64, текст Bold 24: TextMuted, у выбранного Background. Выбор показывает Accent-ползунок `Knob` (RoundedRect12 ×1.2, радиус 10): он едет к выбранному пункту за `_baseDuration` с OutCubic, а при открытии панели ставится на место без анимации в `LateUpdate`.

**Цвет кнопки принадлежит `ButtonFeedback`.** Если фича красит `Visual` кнопки с `_useColorLerp`, делает это только через `ButtonFeedback.SetColors(normal, hover)` (применяется сразу, без твина) и возвращает базу через `RestoreColors()`; прямое присвоение `Image.color` на таком `Visual` запрещено: `ButtonFeedback` перетрёт его на следующем `Refresh`.

**Состояние «продано» (SOLD / SOLD ALL) ≠ disabled.** Кнопка остаётся `interactable == true` (иначе `_disabledGroup` затемнит её до 0.4), клики блокируются `CanvasGroup.blocksRaycasts = false` на корне кнопки. Вид: заливка `SurfaceRaised` через `SetColors`, подпись `TextMuted`; у SOLD ALL глянец-градиент (`_sellAllGradient`) скрыт. Спрайт не меняем: `Visual` стоит под `Mask`, контурный спрайт спрятал бы подпись. `SkinRevealSlot` (`_sellGroup`) и `SkinRevealPanel` (`_sellAllInputGroup` на корне SellAllButton) делают это сами.

**Переключение вкладки во время `ResultRevealDelay` контракта:** скин попадает в инвентарь без ревила (принято, не баг).

**Вложенные `Canvas` как граница перерисовки.** Лента слота кейса (`SlotMachineCell/.../HorizontalSkinsSlotMachine`), сетка содержимого кейса (`Grid`) и LIVE DROPS (`OthersDropBar/Content`) лежат на своих `Canvas` (`overrideSorting` выключен, каналы шейдера как у корня). `GraphicRaycaster` только там, где есть кнопки (сетка, лента дропов, лента слота: SELL на раскрытой плашке); графика вложенного канваса без своего рейкастера не кликается. `SkinCard` имеет флаги `_animateFloor` и `_hasFinish`: на `SkinCardSlot` оба выключены (отделку раскрытой плашки включает `SkinSlot`).

**Дропдауны закрываем до модалок.** Дропдауны `SkinPicker` рисуются на своём канвасе поверх всего: хост, блокирующий ввод, показывающий подпись или открывающий ревил/попап, сначала вызывает `SkinPickerController.CloseDropdowns()` (Апгрейд и Контракты делают это в `SetInputBlocked`, `ShowSignature` и перед ревилом).

### 5.1. `SkinCard`: один способ показать скин
Скин показывает только `Features.Skins.UI.Cards.SkinCard` с данными `SkinCardData` (readonly struct, `Features.Skins.Data`), которые собирает `ISkinCardDataFactory` (`Create(Skin)`, `Create(SkinConfig)`, `Create(SkinConfig, Money)`, `Create(Skin, Money)` для места с собственной ценой). Презентер данные вью не собирает, своих вью скина не заводим. Фичевые добавки (шанс, стопка ×N, SELL, бейдж выбора) дочерние элементы вокруг карточки, не форк.

Префабы `Skins/Content/Prefabs/Cards/` (варианты одного базового, ширину задаёт родитель):
| Префаб | Где | Состав |
|---|---|---|
| `SkinCard` (Medium, база) | инвентарь, SkinPicker, цели и вход/выход апгрейда | всё: рамка, свет, пол, иконка, ST/Souvenir-бейджи, оружие, имя, цена |
| `SkinCardLarge` | ревил, попап скина | то же, крупная типографика |
| `SkinCardSmall` | содержимое кейса, лента LIVE DROPS, слоты контракта | иконка, оружие, имя, бейджи, цена опционально |
| `SkinCardSlot` | лента рулетки (`SkinSlot`) | вариант C: Surface, радиус 12 (RoundedRect12), иконка и радиальное свечение редкости (`InnerLight` = `UiGradient` Radial, `_innerLightAlpha` 0.11 под sRGB-реф 0.34) в медиа-зоне слева (`AspectRatioFitter` 268/220, при росте плашки остаётся слева), полоса редкости 4px снизу (`_frame` = Strip: RoundedRect12 под `RectMask2D` высотой 4, углы скруглены); рамка, блик, пол выключены; без текста и переливов (5×N объектов) |
| `SkinCardRow` | исходы контракта (`ContractOutcomeView`) | строка 72px, копия `SkinCardSlot`: без подложки, полоса редкости 4×48 слева, медиа 88×64 с радиальным свечением (`_innerLightAlpha` 0.11), справа оружие (Medium 18, TextMuted) над именем (Bold 22, многоточие); цены и отделки нет (`_hasFinish` = false) |
| `SkinCardScene` | сцена попапа скина (`SkinDetailPopup`) | прежний вид Slot: рамка, свет, пол, иконка, отделка |
- Рамка: `CardFrame16` цвета редкости, внутренний свет (`CardInnerLight`), пол (`Floor`; у Medium/Loud дышит `PulseGlow`, у Quiet статичен), `AsyncImage` иконки.
- Износ на карточках не показывается (ни в одном размере); износ виден только в `SkinDetailsPopup` (полное имя).
- Отделка (`SkinFinish`, правила `SkinFinishRules`, Souvenir побеждает): StatTrak = `ScanlineSweep` «Сканер» (оранжевая развёртка + бегущая линия), Souvenir = `SparkleField` «Искры» (золотое сияние + мерцающие блёстки, пул до 6 Image внутри карточки). Включаются в `OnEnable`, гасятся в `OnDisable` и `Clear()`; в `SkinCardSlot` отделки нет (`_hasFinish` = false).
- Раскрытая плашка ленты (`SkinSlot`, `Features.SlotMachine`): `ShowDetails(data, sellPrice, rarityTitle, revealSize)` включает инфо-блок справа от медиа-зоны (`revealSize.MediaWidth` + 6, справа 22; размеры в дизайн-пикселях x1, ряд масштабирует ячейка; нижний предел текста `HorizontalSlotMachineConfig._minInfoTextScale` 0.66 от x1: при меньшем масштабе ленты `Info/Content` увеличивается компенсацией, а его rect уменьшается на ту же долю, так что блок остаётся в зоне инфо): чип ST™/SOUVENIR (28/18, RoundedRect12 ×1.5 = радиус 8) + редкость (Bold 16, цвет редкости), оружие (Medium 20, TextMuted), имя (Bold 32, многоточие), цена (Bold 34, Accent, `NumberCounter` от 0 без вспышки) + SELL (Success, высота 56, текст 22, Visual-паттерн). Строки появляются каскадом (alpha, шаг 0.05, блок едет на 10px), рамка цвета редкости α 0.8 (RoundedOutline16 ×4/3 = радиус 12), отделка на всю плашку (`ScanlineSweep` приглушённый / `SparkleField`). `PlayLoudness` (Medium+) пульсирует внешний контур `PulseFrame`, `PlayBestPunch` = `ScalePunch` 1.05 на `Visual`, `SetSold` = SOLD (SurfaceRaised + TextMuted, `blocksRaycasts` false), плашка α 0.55. `ResetState` (возврат в пул) всё гасит.
- Состояния: `SetSelected` (Accent обводка + Check), `SetDimmed` (продан, `_dimmedAlpha`), `SetInteractable`. `PlayAppear()` даёт `ScalePunch` при появлении (лента LIVE DROPS у громкого уровня).
- Перф: карточки из `ComponentPool<T>` (пул прогревается `Prewarm(count)` до первого показа: лента слотов, ревил); твины с `SetUpdate(true)`/`SetLink`. Ёмкость DOTween задаёт `Kernel.Services.DOTweenCapacityInitializer` из `ProjectKernelConfig` (`_tweenersCapacity`, `_sequencesCapacity`).

### 5.2. `SkinReveal`: один экран результата
Панель `SkinRevealPanel` (`Features.Inventory`, префаб `SkinRevealPanel.prefab`, слоты `SkinRevealSlot`) открывается через `IUIPanelsService.OpenWithPayload<SkinRevealPanel, SkinRevealRequest>` только из Апгрейда и Контрактов (кейс показывает результат в ленте, §7 «Спин»). Запрос: список `Skin`, `SkinRevealKind` (`Upgrade`, `Contract`), входы `Inputs` и доплата `Extra` (контракт копирует `_inputs` до очистки). Презентер `SkinRevealPanelPresenter`, учёт продаж `SkinRevealSession` (продано/нет, лучший по цене `GetBestIndex`; продажа только через `ISkinSellService`, продажа на 0 без MoneyBurst).
- Шапка: подпись `Caption` (BodyFont 20, трекинг 20, TextMuted; «UPGRADE SUCCESS» / «CONTRACT SIGNED» из `SkinRevealConfig`) и заголовок = титул редкости лучшей (`ISkinsUIContextDataService.GetRarityTitle`) её цветом, 64, въезжает трекингом (`TextTrackingIn` 40 → 6) в момент раскрытия.
- 1-5 карточек `SkinCardLarge` в ряд, каскадное появление, лучшая последней; масштаб `_cardScalesByCount` (1 карточка = 1.0). Под карточками строка стоимости `[N SKINS · ]вход → результат  ±разница`: вход = Σ `GetSellPrice(Inputs)` + `Extra`, результат = `GetSellPrice(Skins)`, разница Success/Danger, результат досчитывается (`_valueCountDuration`); форматирование в `SkinRevealValueFormatter` (тесты).
- Действия одним рядом h 72 (кнопки в дочернем `Actions/Row`, строка стоимости в `ValueLineRoot`: подъём снизу анимирует ребёнка, не элемент под layout): KEEP (Surface + Stroke, 240) и SELL (Success, 320). При N = 1 SELL = кнопка SellAll с подписью «SELL +цена» / «SOLD +цена», SELL слота выключен (`SetSellEnabled`); при N > 1 SELL под каждой карточкой и «SELL ALL +сумма». Монеты (`MoneyBurst`) только на продаже.
- Анимация по громкости лучшей (§0) «появление → раскрытие → послесвечение», без заряда, тряски и переворота (были, убраны как перегруз), тайминги и альфы в `SkinRevealConfig`. Карты влетают лицом каскадом (`_startDelay`, `_cascadeStep`): `SkinRevealSlot.PlayAppear` масштабирует `AppearRoot` с `_appearStartScale` 0.86 до 1 (OutBack, `_appearDuration` 0.26) и проявляет `CanvasGroup` `CardArea`. Раскрытие лучшей на доле `_revealAppearShare` 0.4 её появления, Medium+: ореол `Glow` (9-slice спрайт `CardGlow`: тонкая рамка цвета редкости + мягкий ореол 56 px снаружи карты, сила 0.4) вспыхивает до `_mediumGlowAlpha`/`_loudGlowAlpha` за `_glowRiseDuration` и оседает до `_mediumAfterglowAlpha`/`_loudAfterglowAlpha`, столб `LightBeam` (эллипс 640×760 по центру карты, pivot 0.5: `UiGradient` Radial, центр 0.5/0.55), тонкое кольцо `ShockwaveRing` (спрайт `RingThin`) `Play(scale, duration)` до 2.2 / 3.4; Loud: `ScreenFlash`, лучи `Rays` (30 тонких) + `RaysSecondary` (`RaysWide`, 16 широких) 1600 px, разгораются с масштаба `_raysStartScale`, вращение 4 и -3 °/с, искры `BurstSparks` (точки `SoftDot`, торможение `_drag`, всплывают, золотой вариант без окраски `_ignoresTint`). Искры и эффекты под карточками. Цена на карте досчитывается с нуля (`_priceCountDuration`), строка стоимости и кнопки поднимаются снизу (`_valueRiseOffset` 10 / `_actionsRiseOffset` 16, кнопки через 0.4 / 0.65 с). Quiet без света. `CardArea` слота не ловит клики (`CanvasGroup.blocksRaycasts` = false): масштаб нажатия `ButtonFeedback` карточки иначе отрывает её от ореола. Полная длительность Loud около 1.3 с. `ISkinRevealNotifier.Notify` шлётся при раскрытии лучшей (`BestRevealed`); закрытие раньше тоже шлёт.
- Апгрейд: успех = короткая сцена в панели, затем ревил; провал остаётся в панели: входные карточки трясутся, обесцвечиваются и распадаются, вспышка Danger, «LOST». Контракт: подпись, затем ревил.
- Попап скина `SkinDetailsPopup` (Inventory, префаб `SkinDetailPopup.prefab`): слева сцена `SkinCardScene`, справа оружие, имя H2, чипы (ST/SOUVENIR + износ), шкала float, цена и SELL; закрытие крестиком 64x64 и тапом по подложке.

## 6. Эффекты (`Shared.UI.Effects`, DOTween)
| Компонент | Назначение и куда вешать |
|---|---|
| `ButtonFeedback` | hover 1.03 / press 0.96, лерп цвета, общий disabled-вид (`_disabledGroup`); на корень каждой Button, `_target` = Visual |
| `PanelAppear` | fade + сдвиг по Y 24 -> 0 за 0.25s при OnEnable; на дочерний Content панели, не на элемент под LayoutGroup (OnValidate предупредит) |
| `StaggeredAppear` | каскад появления детей (шаг 0.03s); на контейнер сетки/списка |
| `PopupAppear` | backdrop fade + scale карточки 0.9 -> 1 OutBack; на корень попапа |
| `PulseGlow` | пинг-понг альфы; CTA, live-точка, пол карточки Medium/Loud, победный слот |
| `ShineSweep` | диагональный блик по главной CTA раз в 3s; `_area` с Mask |
| `TabIndicator` (+`TabIndicatorItem`) | подчёркивание едет к активному табу; панель хаба |
| `NumberCounter` | число тянется к новому значению 0.4s, вспышка Success/Danger; баланс |
| `MoneyBurst` (+`MoneyBurstVariant`) | пул Image-частиц (`Textures/UI/Particles`): награда кликера, продажа, искры ревила (`PlayAt(rect, count[, tint])`, tint умножается на цвет варианта; `_drag` = торможение, `_fadeInShare` = плавное появление, положительная гравитация = всплывают; вариант с `_ignoresTint` не окрашивается) |
| `SelectionKnob` | ползунок выбора в капсуле (Accent `RoundedRect12`, ездит к центру выбранного пункта `Select(RectTransform)`, `null` прячет); x1-x5 спина кейса и множитель апгрейда |
| `TextTrackingIn` | заголовок «въезжает» трекингом (`characterSpacing` from → to + alpha); заголовок `SkinReveal`. Кегль подбирает сам один раз по конечному трекингу (`_minFontSize`..`_maxFontSize`, `Refit()` при смене ширины), начальный трекинг ужимает под ширину (`TextTrackingMath`): TMP auto-size на том же тексте не включать, иначе буквы растут во время въезда |
| `ScalePunch` | пунш масштаба 1.12; победный слот, появление карточки |
| `ScreenFlash` | вспышка цветом на весь экран, пик `_peakAlpha` 0.025; на последний ребёнок панели |
| `RotateLoop` | вращение лучей ревила |
| `ShockwaveRing` | ударная волна (scale + fade) |
| `UiGradient` (+`UiGradientShape`) | `BaseMeshEffect` градиента: Linear (`_angle`, `_startColor` → `_endColor`, вершинный цвет) и Radial (`_center`, `_radius`, нужен материал `UiRadialGradient.mat`, OnValidate предупредит); `PlayerBand` и `RarityGlow` в `OthersDropItem` |
| `ScanlineSweep` / `SparkleField` | отделка ST «Сканер» / Souvenir «Искры» внутри `SkinCard` |

Две конвенции для каждого эффекта:
1. Твины с `SetUpdate(true)` и `SetLink(gameObject)`; в `OnDisable` они убиваются и объект возвращается в итоговое состояние (alpha 1, rest scale).
2. Сериализованные ссылки назначаются до активации объекта. Значения тайминга и цвета лежат на компоненте/конфиге, не в коде; не менять тайминги, на которые рассчитывают презентеры.

## 7. Экраны
Ниже ландшафт. Чем отличается портрет: §8.2.
- GameHub: верхняя панель 96px (Surface + кромка Stroke с `AccentEdge`): логотип + «OPEN CASE», табы по важности (CASES, INVENTORY, SHOWCASE, UPGRADE, CONTRACTS, EARN: путь игрока «открыл → посмотрел → вложил», SHOWCASE рядом с инвентарём, у него отметка `Badge` (Circle 10, Accent), когда банк витрины заполнен наполовину; текст табов 22, отступы 10, чтобы шесть табов влезли до баланса; EARN последним как запасной заработок; порядок = порядок детей `TabsButtons`; иконка + Caption, `TabIndicator`), справа пилюля баланса (`NumberCounter`) и профиль (тап открывает настройки). Слева лента LIVE DROPS (`OthersDropBar`: плашки `OthersDropItem` из пула, новые сверху, только дроп дороже порога, свой дроп выделен, у Loud при появлении `PlayAppear`).
- Кейсы: H1 категории с акцентной полосой; плитка `CaseView` красится цветом своего кейса (`CaseConfig.ContextData.AccentColor`, не Accent и не редкость): `BottomGlow` (`UiGradient` Radial из центра нижнего края, радиус (0.7, 0.372) от плитки, как `radial-gradient(70% 60%)` на нижних 62% в рефе; alpha 0.16, hover не меняет; пустой цвет кейса → `_fallbackAccentColor` #BEC8D7 через `CaseAccentColors.Resolve`), подиум под кейсом `Pedestal` (линия 200×2, alpha 0.9), `PedestalHalo` выключен (alpha 0); hover: рамка цветом кейса (alpha 0.7). Название до 2 строк (autosize Caption..22, выравнивание по низу). Пилюля цены Scrim, текст TextPrimary, монета `icon_coin` Accent.
- Спин: шапка (Back ghost; иконка кейса на радиальном свечении цвета кейса `Halo` + `Pedestal`, рядом «OPENING CASE», H1 название, «N ITEMS»; цвет через `CaseAccentColors.Resolve`, при OPEN иконка пунчится). Ленты на всю ширину: слоты `SkinCardSlot`, полоса `Band`, указатель C (линия Accent с градиентом по краям и точками на концах, при раскрытии гаснет), затухание по краям (§3). Масштаб лент по множителю из таблицы `CaseSpinConfig._spinScalesByCount` (`GetSpinScale`: 1 / 0.91 / 0.8 / 0.68 / 0.58 для x1-x5), высота ячейки = дизайн × масштаб. Строка действий (SELL ALL, чипы x1-x5, OPEN) липкая (`StickyBottom`, §8.1): при коротком контенте стоит под лентами, при длинном прилипает к низу. OPEN прокручивает так, чтобы ленты и строка действий поместились (`ScrollTargetMath`, `_scrollMargin`). Лента в покое заполнена, слот под указателем; спин доводится к центру (`SettleDeviationShare`). Победа: когда остановились все ленты, выигрышные плашки растут (`RevealGrowScale`) и показывают инфо, цену и SELL (§5.1), остальные слоты приглушены. Громкость (Medium+): пульс контура плашки; у лучшей и громкой: пунш плашки, `ShockwaveRing` цветом редкости, `ScreenFlash`. SELL ALL (при N > 1) и «SOLD ALL +сумма» как в §5.2; следующий OPEN прямо с раскрытых плашек: ленты гаснут (`_respinFadeDuration`) и пересобираются. Содержимое кейса сеткой `SkinCardSmall` с шансом редкости.
- Инвентарь: H1 + счётчик и сумма, SELL (Success), `SkinPicker` с `SkinCard`; выбранный: Accent обводка + Check; пустое состояние «NO SKINS YET». Фильтры и сортировка дропдаунами.
- Апгрейд: без подзаголовка и подписей рядов. Вход (первый выбранный + стопка ×N) и цель крупными карточками 288×336 (ряд карточек = вся ширина колонки 840 на 1920), пустые: `DashedOutline16` + «+» / «?» без текста; между ними циферблат шанса 208 (`UpgradeChanceDial`, шанс только здесь) и UPGRADE шириной 224. Ряды колонки через 64, цели высотой 248: колонка занимает высоту до низа, нижний ряд на уровне пагинатора пикера. Ниже одна строка h 72: капсула множителей (как x1-x5 спина: Surface + Stroke, `SelectionKnob`) и компактный блок доплаты (Surface + Stroke: «+$», тонкий трек TextMuted, значение-поле без рамки, чип MAX SurfaceRaised). Цели: один ряд из `UpgradeConfig.TargetsCount` = 5 карточек `SkinCardSmall` без бейджа шанса, ширина от колонки, ⟳ в конце ряда; пустое состояние = 5 призрачных плашек Surface α 0.55. Ряды тянутся по ширине колонки (на 1680 длинные имена целей обрезаются многоточием). Счётчик пикера скрыт. Успех ведёт в `SkinReveal`, провал «LOST» в панели.
- Контракты (G1): справа сетка 5×2 слотов `SkinCardSmall` (пустой: `DashedOutline16`, «+» только на следующем пустом, номеров нет; ширина ячеек под колонку через `GridColumnsFitter`), под ней панель исходов (Surface + контур Stroke, радиус 16): сверху TOTAL (сумма входов, Accent) и OUTCOME (диапазон «мин – макс»: минимум нижних и максимум верхних границ цен исходов с учётом StatTrak, `IContractService.GetOutcomePriceBounds`), ниже вертикальный скролл в 2 колонки строк `SkinCardRow` + шанс (пул `ComponentPool`, тонкий скроллбар 6px, при смене состава исходов скролл наверх). Пусто: «—» в списке и в OUTCOME. Внизу колонки CTA 420×72 «SIGN CONTRACT · N/10» (счётчик скрыт на 10/10). Подзаголовка, шапки CONTRACT/TOTAL VALUE и счётчика пикера нет. Попап подписи (J3) 1240×920 по центру области вкладки: заголовок H1 + подпись Caption; две карточки обмена (фон Background, контур Stroke 2, прямые углы; у YOU GET контур цвета редкости исхода α 0.35), в шапке каждой слева подпись, справа цена 34 Bold (сумма TextPrimary, диапазон Accent); входы плитками `SkinCardTile` 88 сеткой 5×2, исход — ячейка 184 с непрозрачными силуэтами исходов (Background, поверх света и пола) по очереди (1.2 с, кроссфейд 0.35 с). Поле подписи SurfaceRaised + Stroke 2 (на пороге не подсвечивается), оранжевые уголки 44×4, «SIGN HERE» до первого штриха, чернила AccentLight. Под полем полоса чернил 12 px (Accent → Success) и SIGN TO CONFIRM → READY; на пороге печать SIGNED (Success, рамка 6, −12°, удар 1.8 → 1) и пульс CONFIRM (0.08–0.2). Результат в `SkinReveal`.
- Витрина (G3 + I3): H1 + «N / M FILLED · M / 20 SLOTS»; сетка 3 колонки (`GridColumnsFitter`), высота ячейки 300, зазор 20, отступ сетки 8 (наведение без увеличения: `ButtonFeedback` hover 1, press 0.98, чтобы ничего не вылезало за край скролла). Заполненный слот без кнопок, кликается целиком: `SkinCardSlot` с чипами ST/Souvenir растянут на ячейку (полоса редкости снизу; в override префаба `Stage` с иконкой по центру по горизонтали, `InnerLight` растянут на весь слот, у него выключен `AspectRatioFitter`), стекло `GlassGlare` (белый, alpha 0.07, без raycast), снизу слева имя Bold 24 и доход Bold 30 Accent + «/ h» 20 TextMuted. Пустой: Surface + `RoundedOutline16` Stroke, по центру `icon_showcase_place` 120 TextMuted и «PLACE SKIN» 22. Покупка: `DashedOutline16` (Tiled), «NEW SLOT · n / 20» 20 + цена Bold 34, тап = покупка (неактивна без денег). Нижняя строка 136px (Surface, отступы 32): INCOME (Bold 40 Accent + «/ h» 24), BANK (сумма Bold 40, «/ ёмкость» 26 TextMuted, кнопка ⇧ 64×64 (Button, `icon_arrow_up`, скрыта на последнем уровне), справа «FULL IN …» 20, полоса 14 Accent), COLLECT 260×88 с `MoneyBurst`. Попап банка 1280×600: «BANK SIZE» + подсказка 22, десять карточек уровней сеткой 5×2 (`GridLayoutGroup`, ячейка 230.4×216, зазор 16; SurfaceRaised, «LV n», «holds», ёмкость Bold 34 автоподбор), внизу 56: купленные «✓ OWNED» Success, следующий — Button с монетой и ценой, а вместо «holds» прирост ёмкости Success 18 Bold со стрелкой `icon_arrow_up` («↑ +800.00 $»; без рамки: рамка читается как выделение), дальние приглушены (alpha 0.6, цена Faint). Попап замены (окно = панель минус 120 по бокам и 60 сверху/снизу): слева 380 — «SWAP SKIN»/«PLACE A SKIN» 36, «SLOT n · IN IT NOW / EMPTY», вид слота (тот же `ShowcaseSlot`, без клика), «+$ → +$ / h» 26 (до выбора «Tap a skin to compare»), SWAP/PLACE 80 (активна после выбора), REMOVE ghost Danger; справа `SkinPicker` (сортировка по цене по убыванию, карточки с «+$X / h» вместо цены, выбор — `SkinCardState.Selected`).
- Уровень в шапке: `LevelRing` (кольцо опыта `RingClosed` вокруг значка, номер на плашке снизу); «+N XP» всплывает под кольцом на своём канвасе. Счётчик `CountBadge` на CASES вне лейаута (`ignoreLayout`), чтобы не двигать вкладки.
- Бесплатные кейсы: блок FREE CASES первым над каталогом, горизонтальная лента `FreeCaseView` (Accent-обводка, «N FREE OPENS», OPEN); без открытий блока нет.
- Новый уровень (`LevelUpPopup`): значок, «LEVEL N», награда, OPEN NOW и LATER; фон почти непрозрачный. Обычный уровень спокойный: синее свечение, без лучей. Круглый (каждый 10-й): слияние деталей значка, вспышка, лучи, у каждого десятка свой цвет свечения. Несколько уровней сразу: до 5 иконок и «N FREE CASES». Тап по фону пропускает анимацию.
- Профиль (`ProfilePopup`): слева значок, уровень и опыт, справа путь из 8 ближайших наград (ближайшая крупнее, Accent-кольцо); шестерёнка ведёт в настройки. В портрете на весь экран.
- Кликер: монета с `Floor` (Accent, `PulseGlow`) и бликом `CardInnerLight` (под `Mask`). Настройки и подтверждение: попапы RoundedRect24.

## 8. Поддерживаемые пропорции и портрет
- Ландшафт: 16:9–16:10, холст 1920x1080. Портрет: ширина окна меньше высоты (`OrientationLayoutConfig._portraitMaxAspect` = 1), холст 720x1560, match 0.5 в обоих. Реальная ширина портретного холста: 720 на 1170x2532, 795 на 1080x1920, 918 на 1536x2048, 694 на 1080x2520. Решает форма окна, а не тип устройства; переключение на лету, без пересоздания панелей и презентеров.
- 4:3 в ландшафте не поддерживаем: Upgrade (правая колонка налезает на пикер, CTA UPGRADE обрезана, чипы множителя режутся на x10, MAX уходит за экран) и Contracts (сетка 5x2 слотов выходит за правый край, итог и исходы обрезаны); верхняя панель хаба перекрывает таб CONTRACTS, сетки инвентаря/пикера прижаты к правому краю.
- **Правишь экран — проверь обе ориентации** и поворот в обе стороны (§10). Префаб один, в нём два набора размеров; отдельных портретных префабов не заводим.
- Размер карточки задаёт родитель (`LayoutElement`/родитель), внутри якоря и Layout Groups; не завязывай раскладку на фиксированную ширину экрана или «справа от ленты есть N px».

## 8.1. Лейаут
- Раскладку делаем компонентами Unity Layout: `Horizontal/Vertical/GridLayoutGroup`, `LayoutElement` (min/preferred/flexible), `ContentSizeFitter`, `AspectRatioFitter`, якоря и `RectTransform`.
- Свою логику лейаута в коде (расчёт позиций, размеров, `anchoredPosition` в цикле) пишем, только если нужное поведение или его часть Unity Layout сделать не может. Пример: равномерный `localScale` содержимого, который layout-группы игнорируют. Тогда кастомной остаётся только эта часть, в виде маленького переиспользуемого компонента в `Shared.UI`, остальное по-прежнему на Unity Layout.
- `ScrollRect`: `Scroll Sensitivity` 30–32 (по умолчанию 1, колесо почти не двигает), во вьюпорте прозрачный `Image` с `Raycast Target`, если у содержимого лучи выключены: иначе скролл не получает ни колесо, ни перетаскивание.
- `Shared.UI.Layout.GridColumnsFitter` — ширина ячеек `GridLayoutGroup` под ширину объекта и `_columnsCount` колонок (ставит `FixedColumnCount`, высота ячейки из префаба). Ширина объекта должна задаваться якорями или родителем, не своим preferred-размером (горизонтальный `ContentSizeFitter` сожмёт её на каждом пересчёте). Пример: слоты и список исходов контракта.
- `Shared.UI.Layout.StickyBottom` — аналог CSS `position: sticky; bottom: 0`. Элемент (`_target`) лежит вне контента `ScrollRect`, но рядом с вьюпортом (якорь и pivot снизу родителя), а в потоке контента вместо него стоит пустой `_placeholder` той же высоты (`LayoutElement`). Каждый кадр перед отрисовкой (`Canvas.willRenderCanvases`) элемент встаёт на нижний край плейсхолдера, но не ниже низа родителя. Так при коротком контенте он стоит в потоке, а при длинном прилипает к низу и скроллится вместе с контентом, когда плейсхолдер уходит вверх. Пример: строка действий спина кейса (`CaseSpinSubPanel/ActionsBar` + `ActionsBarSlot`).
- Элементы родительского канваса рисуются под вложенными `Canvas` (сетка содержимого кейса, ленты слотов), даже если стоят ниже по иерархии. Слою, который должен лежать поверх них (липкая строка, эффекты, `ScreenFlash`), даём свой вложенный `Canvas` (`overrideSorting` выключен, каналы шейдера как у соседних); `GraphicRaycaster` добавляем, только если в слое есть кнопки.
- `Image` со спрайтом `Pill` (и любым 9-slice) отдаёт в лейаут ширину спрайта (64). Фон маленькой плашки клади дочерним объектом с `LayoutElement.ignoreLayout`, а не на объект с группой.

## 8.2. Портрет: экраны
- Каркас хаба: шапка (логотип, баланс, аватар; имя скрыто), внизу шесть вкладок «иконка над подписью», индикатор на верхней кромке, отметка банка у иконки SHOWCASE. Всё внутри безопасной зоны (`SafeAreaFitter`), фон шапки и вкладок красит край экрана.
- LIVE DROPS: горизонтальная лента вверху вкладки CASES, уезжает со скроллом, новый дроп слева; на других вкладках и на экране кейса её нет, дропы копятся. `OthersDropBar` один, у него два вьюпорта (`_landscapeViewport`, `_portraitViewport`), плашки переезжают между ними.
- Кейсы: ячейка от 270 (2 колонки на телефоне, 3 на планшете). Экран кейса: BACK иконкой, x1–x5 и OPEN закреплены внизу, SELL ALL делит строку с OPEN. Высота лент `CaseSpinConfig._portraitSlotHeightsByCount` (215 / 215 / 215 / 188 / 161; для x1–x3 выше нельзя: раскрытая плашка упрётся в края экрана) — верхняя граница, на низком окне ужимаются до `_portraitMinSlotHeight` 118 (`ReelHeightMath`), дальше прокрутка.
- Выигрыш: плашка раскрывается как в ландшафте (`SlotRevealLayout`, одна формула: рост 1.18 + инфо 340, соседние скины видны по бокам), не на всю ширину экрана. Портрет меняет только инфо (`SkinSlotInfoLayout`, профиль `_portrait`): текст не мельче 17 единиц на экране, зона нажатия SELL 81, чип ST/SOUVENIR над редкостью, а не слева от неё. Высота ячейки держит запас под рост плашки, как в ландшафте.
- Инвентарь: сетка по страницам без скролла, CANCEL / SELECT ALL / SELL закреплены внизу только в режиме выбора.
- Апгрейд и Контракты: один вертикальный скролл, кнопка действия закреплена над вкладками, пикер 3 ряда. Тап по пустому слоту прокручивает к скинам (`PickerPortraitScroll` + `ScrollFocus`). Кнопка пишет шанс (`UPGRADE · 61%`, `UpgradeButtonCaption`). Исходы контракта ниже скинов, чтобы сетка не прыгала под пальцем.
- Подпись и выбор скина витрины — на весь экран, банк — окном по высоте содержимого (`ContentHeightFitter`), детали скина — сцена сверху.
- Результат: одна карточка по центру, масштаб `SkinRevealConfig._portraitCardScale` 1.3 с ужатием под высоту (`ScaleFitMath`), KEEP и SELL внизу (1 : 1.6, высота 100). Несколько карточек в портрете отдельной раскладки не имеют: апгрейд и контракт дают одну.
- Поворот: вкладка, попап, выбранные скины, цель, доплата, фильтры остаются; дропдауны закрываются; идущий спин сразу встаёт в итог и раскрывается; экран кейса вне покоя прокручивается к лентам; чернила подписи стираются (поле меняет пропорции, `InkTextureSize`); Апгрейд и Контракты прокручиваются наверх.

## 8.3. Портрет: размеры
- Рефы рисуем в pt для телефона 390x844: `pt × 1.85` = единицы портретного холста.
- Зона касания: основные кнопки и вкладки ≥ 81 (44 pt), фильтры и сегменты ≥ 70. Визуал может быть меньше зоны (`raycastPadding`).
- Кегли те же, что в ландшафте; подписи вкладок, кнопок и карточек не меньше 17. Исключение: плотная лента LIVE DROPS (оружие 12, имя 15, как в ландшафте).
- Колонки считаем от минимальной ширины ячейки (`GridColumnsFitter._minCellWidth`): скины 200, кейсы и витрина 270, уровни банка 250.
- Один скролл на ось: вертикального скролла внутри вертикального нет.

## 8.4. Портрет: как устроено (`Shared.UI.Layout.Orientation`)
`OrientationRoot` стоит на корневом канвасе (хаб и `SkinRevealPanel`), следит за размером окна и безопасной зоной, меняет `CanvasScaler`, рассылает `Changed`, затем в `LateUpdate` зовёт `IOrientationRefreshable.RefreshLayout` у активных объектов (сначала `SafeAreaFitter`).

| Компонент | Что хранит на ориентацию |
|---|---|
| `OrientationRect` | якоря, pivot, позиция, размер |
| `OrientationLayoutElement` | min / preferred / flexible, `ignoreLayout` |
| `OrientationAxisLayout` + `AxisLayoutGroup` | ось группы (горизонталь ↔ вертикаль), отступы, spacing, выравнивание, порядок |
| `OrientationGrid` | ячейка, зазор, колонки, `GridColumnsFitter` / `GridPageCapacity` |
| `OrientationText` | кегль (минимум > 0 включает auto-size), выравнивание, перенос |
| `OrientationActive` | какие объекты и компоненты включены |
| `OrientationBurst` | радиус и разлёт `MoneyBurst` |
| `OrientationPlacementSet` | родитель и порядок блоков; `_portraitObjects` — контейнеры, живущие только в портрете |
| `OrientationOverlay` | попап поверх шапки и вкладок в портрете (свой `Canvas`, order 10) |
| `SafeAreaFitter` | в портрете садится в `Screen.safeArea`; родитель во весь экран |

Профили снимаются `Capture(orientation)` (кнопка Reset снимает оба; у `OrientationText` переснимай обе ориентации вместе, иначе перенос начнёт управляться случайно). Панели, которой нужен пересчёт (ленты, ползунки, подпись), даём `IOrientationRefreshable`.

Ловушки:
- **Утечка портретных чисел в ландшафт.** Если ось управляется layout-группой только в портрете, после поворота обратно на объекте остаются портретные числа. Нужен `OrientationRect` / `OrientationLayoutElement` с ландшафтным профилем. Обычный старт в ландшафте этого не покажет: проверяй ландшафт после портрета.
- `GridColumnsFitter`: у сетки в layout-группе `minWidth` = 0 в портрете, иначе сужение окна (1000x1050 → 1170x2532) оставляет её обрезанной. Выключенный фиттер размеры не отслеживает.
- Два писателя одного свойства: адаптер не ставим на объект, который двигает `PanelAppear`, твин или код (`anchoredPosition` строки стоимости в `SkinReveal`). Ставь на родителя.
- Неактивный объект: `Changed` и `RefreshLayout` до него не доходят, адаптеры применяются в `OnEnable`; свой пересчёт панель тоже повторяет в `OnEnable`.
- Попап, который открывают через `SetActive`: раскладку меняем постоянными контейнерами и `OrientationAxisLayout`, а не переносом объектов.
- Попап внутри `SafeFrame`: затемнение на 200 шире кадра с каждой стороны, иначе полоса у выреза не затемнена. Родитель `OrientationOverlay` растянут и не управляется layout-группой.
- Вложенный префаб с override в хосте: ландшафтный профиль снимай в хосте (`SettingsPanel` в `GameHub.prefab`).
- `GridPageCapacity.Capacity` в `RefreshLayout` ещё старая: слушай `CapacityChanged`.
- Прокручиваемое внутри вертикального скролла: горизонтальный список `NestedScrollRect`, слайдер `NestedSlider` (вертикальный жест уходит экрану, значение не меняется, `ScrollGestures`). Обычный `Slider` менял бы сумму доплаты при прокрутке.
- `ScrollTailReserve` держит запас под низ скролла, чтобы прокрутка к пикеру работала и при коротком хвосте; `ContentHeightFitter` (окно по содержимому, не выше родителя): `_chromeHeight` = высоте шапки и отступов, то есть отступам скролла внутри окна, меняем вместе.

## 9. Do / Don't
- Do: токены из `UiTheme`; Rubik; спрайты из `Generated`; `Visual`-паттерн; `SkinCard` для любого скина (исключение: лента LIVE DROPS, своя плашка `OthersDropItem`); `SkinReveal` для любого результата; `ButtonFeedback._disabledGroup` для выключенных CTA; `AsyncImage` для контента; `PanelAppear` на Content; `Validate Sliced Images` после правок UI; проверка скриншотом в обеих ориентациях.
- Don't: свои цвета, шрифты и disabled-спрайты в префабах; тени; отдельные glow-пятна за иконками; цвет редкости в обычном тексте; свои вью скина или свой экран результата; Pill-множитель 1 на тонких полосах; PanelAppear на элементе внутри LayoutGroup; магические числа в эффектах; открывать модалку, не закрыв дропдауны `SkinPicker`; правка YAML префабов при открытом редакторе (только `PrefabUtility`).

## 10. Как проверять (Unity MCP)
1. Play из `BootstrappScene`, пройти экран через `execute_code` (найти `Button`, вызвать `onClick.Invoke()`).
2. Размер кадра: `PlayModeWindow.SetCustomRenderingResolution` (1920x1080), иначе скриншоты 855x482 и эффективные размеры текста не те. Скриншот: `manage_camera` action `screenshot` (`include_image`, папка внутри проекта, например `Temp/opencase-shots`, не коммитить).
3. Unity должен быть frontmost: без фокуса player loop не тикает (чёрный кадр, вечный спиннер, анимации стоят). Белые кадры вместе с «PlayerLoop called recursively» в консоли = артефакт захвата, а не баг игры (замерено покадрово: вспышки не выше `_peakAlpha`); перепроверь после очистки консоли.
4. Без фокуса: `EditorApplication.isPaused = true` + `EditorApplication.Step()`, анимации прыжком `TweenExtensions.Goto`.
5. `read_console` без ошибок; EditMode через `run_tests` (см. AGENTS.md); `Tools/UI/Validate Sliced Images`.
6. Обе ориентации. Ландшафт 1920x1080 и 1680x1050. Портрет 1170x2532 (телефон), 1080x2520 (узкий 9:21), 1080x1920, 780x1328 (браузер с панелями), 1536x2048 (планшет), 1000x1050 (почти квадрат).
7. Повороты: портрет → ландшафт (сравнить с ландшафтом при свежем старте), ландшафт → портрет, широкий портрет → узкий (1000x1050 → 1170x2532) без ландшафта между ними; поворот с открытым попапом, с выбранными скинами, пока вкладка закрыта.
8. `Screen.width`/`safeArea` и raycast внутри `execute_code` берутся от окна редактора: размер бери из `canvas.pixelRect`, лучи меряй из player loop. В Device Simulator по той же причине попап, открытый через `onClick.Invoke()` из `execute_code`, встаёт со сдвигом: вызывай из player loop. Безопасную зону проверяй там же (`PlayModeWindow.SetViewType(PlayModeViewTypes.SimulatorView)`, телефон с вырезом).
