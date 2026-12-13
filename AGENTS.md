# OpenCase: карта проекта для агентов

Unity-игра про открытие кейсов (скины, инвентарь, продажа). Читай этот файл в начале сессии. Проектируешь фичу, сервис или заметно меняешь существующий: читай `ARCHITECTURE.md` (переиспользование, слои, работа на масштабе). Работаешь с UI или префабами: читай также `UI_DESIGN.md` (токены, типографика, эффекты, правила). Добавляешь сущность, связь между сущностями или сейвы: читай `IDS.md` (типизированные id `EntityId`). Меняешь экономику (цены кейсов, шансы, кривые float, RTP апгрейда): читай `BALANCE.md` и дописывай туда концептуальные изменения.

## 1. Стек
- Unity 6000.3.25f1, URP.
- Zenject (форк QCore), UniTask, Addressables, DOTween, NaughtyAttributes.
- QCore: UI (панели, презентеры), StateMachine, Tools, AddressablesWrapper (пакеты, не трогаем).
- NuGetForUnity: CsvHelper (`Assets/packages.config`). NSubstitute не используем (см. раздел 8).

## 2. Карта сборок
Код живёт в `Game/{Kernel,Shared,Features/*}` внутри `Assets`. Имя asmdef = корневой namespace = путь без `Assets/Game/`.

| Сборка | Путь | Назначение | Зависит от (наши) |
|---|---|---|---|
| `Shared` | `Assets/Game/Shared` | Lifecycle-интерфейсы, `BindPanelPresenter`, SelectableSet, Tools, общие шрифты/текстуры/шаблоны, `Shared.Tools.Pooling.ComponentPool<T>` (`Get`/`Release`/`Prewarm(count)`; пул компонентов UI: лента слотов, карточки OthersDrop, частицы `MoneyBurst`, всплывающие награды), `Shared.Identifiers` (`EntityId`, `EntityIds`, см. `IDS.md`), `Shared.Economy` (`IResource<T>`, `Money` в центах, `MoneyMath`), `Shared.UI.Theme` (`UiTheme`), `Shared.Tools.Random` (`IRandomSource`: единый источник случайности, биндинг `UnityRandomSource` в `ProjectInstaller`; расширения `GetRandom` для `WeightedMap`/списков, `Shuffle`; в тестах `FakeRandomSource` из `Shared.Tests.EditMode`), `Shared.UI.Effects` (в т.ч. `ButtonFeedback` с общим disabled-видом через `CanvasGroup`, `CardFlip`, `RotateLoop`, `ShockwaveRing`, `ScanlineSweep`, `SparkleField`, `UiGradient`: линейный градиент вершинным цветом и радиальный через единственный свой UI-шейдер `Content/Shaders/UiRadialGradient`, правила в `UI_DESIGN.md` §3/§4), `Shared.Tools.UI.SlicedSpriteMath` (множитель 9-slice), `Shared.Tools.Colors.ColorExtensions` (`WithAlpha`), `Shared.Tools.UI.ScrollTargetMath` (`GetTopToShow`), `Shared.Tools.UI.ReelWindowMath` (`GetFirstIndex`: первый индекс окна виртуальной ленты), `Shared.UI.Layout.StickyBottom` (липкая нижняя панель, `UI_DESIGN.md` §8.1), `Shared.UI.Layout` (`GridPageCapacity`: вместимость `GridLayoutGroup` по размеру), `Shared.ContentLoading` (`IContentLoader`: загрузка контента по требованию со счётчиком ссылок, неиспользуемое уходит в LRU-кеш по группам `AssetGuid` с бюджетом `ContentLoadingConfig.CacheBudgetMegabytes`, размер считают `IContentSizeEstimator` (`TextureContentSizeEstimator`), `ARCHITECTURE.md`; `AsyncImage` + `ContentImageSource` для показа спрайтов, `ContentLoadingConfig`; индикатор `Shared.UI.LoadingIndicator`; Addressables спрятан за `IContentAssetSource`), `Content/Configs/UiTheme.asset` | нет (+ Unity.Addressables, Unity.ResourceManager) |
| `Shared.Editor` | `Assets/Game/Shared/Editor` | `EntityIdPropertyDrawer<TId>` (поле + выпадающий список id с поиском); генератор атласов `Tools/Sprite Atlases/Rebuild` (правила в `Content/SpriteAtlasesConfig.asset`: папка или каждая подпапка → атлас, `Max Size` спрайтов и сжатие атласа по платформам, регистрация атласа в своей группе Addressables, после пересборки перепривязка ссылок через `ISpriteReferencesRelinker`); `AtlasedSpriteReferences` (ссылка на спрайт внутри атласа: GUID атласа + имя спрайта; `TryRelink` перепривязывает к атласу, который пакует спрайт) генератор UI-спрайтов `Tools/UI/Generate Sprites` (`UiSpriteGenerator`, `Shared/Content/Textures/UI/Generated`), валидатор 9-slice `Tools/UI/Validate Sliced Images` (`SlicedImagesValidator`, тест `SlicedImagesTests` в `Shared.Editor.Tests.EditMode`); UI-атласы `UI_Shared`/`UI_Clicker` в режиме Include in Build (`_registerInAddressables` = 0, см. `UI_DESIGN.md` §3.2) (только Editor) | Shared (+ Unity.Addressables, Unity.Addressables.Editor) |
| `Features.Wallet` | `Assets/Game/Features/Wallet` | обобщённый кошелёк `IWallet<TResource>`/`Wallet<TResource>` (ресурс `Shared.Economy.IResource<T>`), мягкая валюта `SoftCurrencyWallet : Wallet<Money>` (центы) | Shared |
| `Features.Skins` | `Assets/Game/Features/Skins` | модели скинов, базы, `SkinFactory`, конфиги; id `SkinId`, `SkinInstanceId`, `SkinCollectionId`, реестр коллекций `SkinCollectionsConfig.asset`; единая карточка скина `UI/Cards/SkinCard` (префабы `SkinCard` Medium / `SkinCardLarge` / `SkinCardSmall` / `SkinCardSlot` (плашка ленты) / `SkinCardScene` (сцена попапа скина) в `Content/Prefabs/Cards`) с данными `Data/SkinCardData` (`SkinCardLoudness`, `SkinFinish`, `SkinFinishRules`; громкость, имена износа (только для попапа скина, на карточках износа нет) и титулы редкостей в `SkinsUIContextDataConfig`); drawer'ы id в `Features.Skins.Editor` | Shared |
| `Features.SlotMachine` | `Assets/Game/Features/SlotMachine` | виджет горизонтальной рулетки (без инсталлера): виртуальная лента (живых плашек только `2*half+1`, твинится логическая позиция прокрутки, плашки при пересечении шага переносятся `SetAsLastSibling`/`SetAsFirstSibling` и переконфигурируются, данные всей ленты в списке `SlotData`), лента покоя (`FillIdle`, слот под указателем), спин с доводкой к центру (`SettleDeviationShare`), раскрытие выигрышного слота `RevealWinSlot` (рост через `LayoutElement`, сдвиг контента, приглушение соседей, указатель гаснет; размеры считает `Data.SlotRevealLayout` → `SlotRevealSize`), `SkinSlot.ShowDetails`/`SetSold`/`ResetState` (инфо-блок, SELL, возврат в пул); параметры в `HorizontalSlotMachineConfig.asset` | Skins, Shared |
| `Features.Inventory` | `Assets/Game/Features/Inventory` | инвентарь, продажа, `SelectedSkinsBuffer`; общее окно выбора скинов `SkinPicker` (префаб `SkinPicker.prefab`, используется в Инвентаре, Апгрейде, Контрактах): страницы с пулом карточек, вместимость от размера контейнера, сортировка (редкость/цена + направление) и фильтры (редкость, StatTrak, Souvenir) выпадающими списками; логика в `SkinPickerModel`, связка с хостом `SkinPickerController` (хост даёт список скинов и состояние карточки `SkinCardState`); `ISkinCardDataFactory` (`CreateIconSource`, `Create(Skin)`, `Create(SkinConfig)`, `Create(SkinConfig, Money)`, `Create(Skin, Money)`); экран результата `SkinReveal` только для Апгрейда и Контрактов (`SkinRevealPanel`/`SkinRevealSlot`/`SkinRevealPanelPresenter`, payload `SkinRevealRequest` + `SkinRevealKind` (`Upgrade`, `Contract`), настройки `SkinRevealConfig.asset`); учёт продаж `SkinRevealSession` общий с лентой кейса (`SellUnsold(ISkinSellService)` возвращает `SkinRevealSale` (индекс + сумма), продажа только по `CanSell`), попап скина `SkinDetailsPopup` | Skins, Wallet, Shared |
| `Features.OthersDrop` | `Assets/Game/Features/OthersDrop` | лента дорогого дропа: в ленту попадают только скины дороже `OthersDropConfig.MinDropPrice` (10 $, строго больше). Чужой дроп: `Services.IOthersDropGenerator.TryNext(out Skin)` (`OthersDropGenerator`: случайный кейс с весом 1/цена × доля веса скинов, способных превысить порог (макс. цена `PriceRange` × множители ST/Souvenir), кейсы с ценой ≤ 0 и без таких скинов пропускаются, карта строится один раз; скин по весам кейса, цена считается до создания скина через `ISkinFactory.CalculatePrice`, перебросы до `MaxGenerationAttempts`, при неудаче `false` и тик пропускается). Дроп игрока: `Features.Inventory.Services.ISkinRevealNotifier.Revealed` (кейс: шлёт `CaseSpinSubPanelPresenter` в момент начала роста плашек, апгрейд и контракт: `SkinRevealPanelPresenter` при открытии ревила, поэтому лента не спойлерит рулетку; провал апгрейда без ревила не попадает), из ревила берётся один самый дорогой скин и показывается, если дороже порога; презентер только таймер и вид, кулдаун в `OthersDropConfig.asset` через `IRandomSource`; плашка ленты своя лёгкая `UI/Views/OthersDropItem` (префаб `OthersDropItem`: прямые углы, иконка сверху на радиальном свечении цвета редкости (`UiGradient` Radial), полоса редкости слева, внизу оружие и имя скина по левому краю; дроп игрока: `SetData(data, true)` включает `_playerDropMarkers` (Accent-полоса справа, заливка `PlayerBand` высотой 44 (`UiGradient` Linear) и тег «YOUR DROP ·» перед оружием), `Clear()` их выключает; данные из `ISkinCardDataFactory.Create(Skin)`), не `SkinCard` | Cases, Inventory, Skins, Shared |
| `Features.Clicker` | `Assets/Game/Features/Clicker` | вкладка EARN: клик/удержание монеты даёт мягкую валюту (`ClickerConfig`: награда, интервал удержания, частицы) | Wallet, Shared |
| `Features.Cases` | `Assets/Game/Features/Cases` | кейсы, спин кейса; `CaseId`, drawer в `Features.Cases.Editor`; цвет кейса `CaseConfig.ContextData.AccentColor` (подсветка плитки `CaseView`) заполняет `Tools/Cases/Fill Accent Colors` (доминантный цвет PNG иконки, `Shared.Tools.Colors.DominantColor`, настройки `Cases/Editor/Content/CaseAccentColorsConfig.asset`); экран спина (`CaseSpinSubPanel`): шапка с иконкой кейса, масштаб лент по множителю `CaseSpinConfig.GetSpinScale(count)`, липкая строка действий (`Shared.UI.Layout.StickyBottom`), прокрутка к лентам (`Shared.Tools.UI.ScrollTargetMath`); ревил, SELL и SELL ALL прямо в ленте (`CaseSpinSubPanelPresenter`, без `SkinReveal`) | Skins, Inventory, Wallet, SlotMachine, Shared |
| `Features.Upgrade` | `Assets/Game/Features/Upgrade` | вкладка UPGRADE: любое число скинов из инвентаря (клик выбирает/снимает, цена входа = сумма, карточка входа: первый выбранный + стопка `UpgradeSourceStack` и бейдж ×N) + множитель → список до `TargetsCount` целей (разные скины, цена около `сумма × множитель` в окне `PriceTolerance`, строго дороже, по возрастанию цены), ⟳ пересобирает список, клик выбирает цель. Доплата мягкой валютой (слайдер, поле, MAX; до центов, максимум = до `MaxChance` и не больше баланса, пересчёт при изменении баланса): шанс `min((сумма + доплата) / цена цели, MaxChance)` (честный, RTP 100%), бросок через `IRandomSource.Roll`; доплата списывается всегда, при провале теряются все входные скины, `UpgradeResult.Rejected` без изменений. Настройки `UpgradeConfig.asset` | Skins, Inventory, Wallet, Shared |
| `Features.Contracts` | `Assets/Game/Features/Contracts` | вкладка CONTRACTS: trade-up CS:GO — 10 скинов одной редкости (ConsumerGrade..Classified, без Souvenir, единый StatTrak) → скин следующей редкости из коллекций входов (шанс кандидата = Σ 1/(10·|K_i|)), float = среднее входов (`ContractService`, `IRandomSource`). Результат открывается в `SkinReveal` (`SkinRevealKind.Contract`). Завершение подписью: `SignaturePad` (рисование чёрным, порог `MinInkCoverage`) на `Shared.Tools.Drawing.InkCanvas`. Настройки `ContractConfig.asset` | Skins, Inventory, Shared |
| `Features.Saves` | `Assets/Game/Features/Saves` | сейвы: `GameSaveData` и части, адаптеры `ISaveReader`/`ISaveWriter` (`WalletSave`, `InventorySave`), `ISaveService`, автосейв `IAutoSaver` (флаг изменений + `SaveConfig.MinInterval` = 5 с, запись в конце кадра; `ISaveWriter.Changed` несёт `SaveUrgency`: `Immediate` (инвентарь) пишется на ближайшем `LateTick` без ожидания интервала, `Regular` (кошелёк, клики) ждёт интервал; точка обязательного сохранения `Shared.Lifecycle.ISaveCheckpoint.Request()`, реализует `AutoSaver`, вызывается при смене вкладки в `GameHubPanelPresenter`), миграции `ISaveMigration`/`SaveMigrator` по JObject (`SaveFormat.CurrentVersion`), хранилище `ISaveStorage` — точка расширения (сейчас `FileSaveStorage`: атомарно tmp→main, main→bak; в WebGL синк IndexedDB через `SaveSync.jslib`) | Wallet, Inventory, Skins, Shared |
| `Features.Settings` | `Assets/Game/Features/Settings` | панель настроек по тапу на профиль: очистка сохранения с подтверждением; команда `IProgressResetter`, реализация в Kernel | Shared |
| `Features.GameHub` | `Assets/Game/Features/GameHub` | главная панель-хаб | Cases, Clicker, Contracts, Inventory, OthersDrop, Settings, Upgrade, Wallet, Shared |
| `Kernel` | `Assets/Game/Kernel` | бутстрап, state machine, DI-корень, фабрика презентеров, `Services.DOTweenCapacityInitializer` (ёмкость твинов из `ProjectKernelConfig`) | все фичи, Shared |
| `Features.RemoteConfigs.Editor` | `Assets/Game/Features/RemoteConfigs/Editor` | импорт конфигов из таблиц `Tools/Remotes Configs Importer` (страницы по очереди, иконки не трогает, итоговый отчёт; опция «Download missing icons after import»), иконки скинов `Tools/Skin Icons` (CSGO-API → `<Id>.png` в папке оружия, режимы Only missing / Repair mismatches / Replace all, dry run, существующие файлы не перезаписывает и не удаляет, после импорта пересобирает атласы (`Tools/Sprite Atlases/Rebuild`) и пишет ссылку на спрайт внутри атласа; настройки `Content/SkinIconsConfig.asset`), экспорт скинов в таблицу `Tools/Skins Sheet Exporter` (CSGO-API + цены market.csgo.com, запись через Google Sheets API сервисным аккаунтом; путь к JSON-ключу в EditorPrefs, ключ в ассеты не кладём), редактор кейсов `Tools/Case Editor` (папка `Cases/`: категории `AllCasesConfig`, скины и веса, живая экономика EV/RTP по модели `SkinFactory`, веса по шансам редкостей, цена под целевой RTP, Monte-Carlo, Push/Pull страницы Cases; настройки `Content/CaseEditorConfig.asset`) ; коллекции скинов `Tools/Skin Collections/Fill From CSGO-API` (пишет `SkinConfig.Collection` (`SkinCollectionId`, `collections[0].name` → `Collection_Xxx`) и дополняет реестр `SkinCollectionsConfig`, импорт таблицы это поле не трогает) (только Editor) | Skins, Cases, Clicker, Shared, Shared.Editor (+ Unity.Addressables.Editor) |

- Граница закреплена asmdef: недопустимая зависимость не компилируется. Новую ссылку добавляй в asmdef только при реальной необходимости.
- Фичи не ссылаются на Kernel. Kernel ссылается на все фичи.

## 3. Анатомия фичи
```
Features/<Name>/
  Features.<Name>.asmdef
  Configs/        классы ScriptableObject-конфигов
  Data/           модели, enum, буферы
  Services/       интерфейсы и реализации
  Installers/     <Name>Installer.cs + <Name>Installer.prefab
  UI/Panels/  UI/Presenters/
  Editor/         свой asmdef Features.<Name>.Editor
  Content/Configs/  Content/Prefabs/  Content/Textures/   ассеты фичи
  Tests/EditMode/ Features.<Name>.Tests.EditMode.asmdef
```
- Пустые папки не создаём. Namespace = путь (`Features.Inventory.UI.Panels`, `Kernel.Flow.States`).
- Ассеты фичи лежат в её `Content/`, не в общих папках. Сцены: `Assets/Scenes`.

## 4. Рецепты
### Новая фича
1. Папка `Features/<Name>/` внутри `Assets/Game` по анатомии, `Features.<Name>.asmdef` (скопируй соседний, оставь минимум ссылок).
2. Инсталлер (рецепт ниже), код, тесты.
3. Kernel: добавь `Features.<Name>` в `Kernel.asmdef`, если Kernel использует типы фичи.

### Панель + презентер
- Панель: наследник `Panel` в `UI/Panels/`, презентер `IPanelPresenter<TPanel>` в `UI/Presenters/`.
- Регистрация в инсталлере фичи: `Container.BindPanelPresenter<TPanel, TPresenter>();` (`Shared.UI.PanelPresenters`). Презентер создаёт `Kernel.UI.PanelPresenterFactory`. Правок в Kernel не нужно.
- Префаб панели: `Content/Prefabs/`; подключение к `PersistentPanelsPrefabsSourceConfig` (`Assets/Game/Kernel/Content/Configs`) делается только для постоянных панелей.

### Сервис с жизненным циклом
- Реализуй `Shared.Lifecycle.IInitializableService` (`Init()`, вызывается в `BootstrapState`) и/или `IAssetsLoader` (сейчас без реализаций, механизм оставлен для будущих блокирующих загрузок; `LoadAssets()` в `LoadingAssetsState`, `ReleaseAssets()` в `CleaningSessionState`).
- Биндинг одной строкой: `Container.Bind(typeof(IService), typeof(IInitializableService), typeof(IAssetsLoader)).To<Service>().AsSingle();`
- Kernel собирает `List<IInitializableService>` и `List<IAssetsLoader>` из контейнера сам.

### Новое место показа контента
1. В префабе вью: на объект с `Image` повесить `AsyncImage`, внутрь положить дочерний префаб `Shared/Content/Prefabs/Templates/LoadingIndicator` (растянут), назначить `_image` и `_indicator` (`UI_DESIGN.md` §5).
2. В данных вью передавать `ContentImageSource` (`new ContentImageSource(IContentLoader, reference)` или фабрика вроде `ISkinCardDataFactory.CreateIconSource`); вью вызывает `asyncImage.Bind(source)`, `Clear()` при очистке. Во вью ничего не инжектим: `IContentLoader` держит презентер/фабрика.
3. Объект активируй до `Bind`, если ключ должен быть захвачен синхронно (передача между экранами).

### Новый конфиг
1. Класс в `Configs/` (ScriptableObject), ассет в `Content/Configs/`.
2. В инсталлере: `[SerializeField] private XxxConfig _xxxConfig;` и `Container.BindInstance(_xxxConfig).AsSingle();`.
3. Назначь ассет в поле префаба инсталлера (в редакторе).

### Новый инсталлер
1. `Installers/<Name>Installer.cs` (`MonoInstaller`, только `[SerializeField]` конфигов + `InstallBindings`).
2. Проще всего создать префаб в Unity-редакторе: пустой GameObject, компонент инсталлера, сохранить как `<Name>Installer.prefab`. Префаб с рукописным `.meta` тоже возможен, но хрупок.
3. Добавь префаб в `_installerPrefabs` в `Assets/Game/Kernel/Resources/ProjectContext.prefab`. Записи ссылаются на fileID компонента MonoInstaller, не GameObject.
4. `ProjectContextTests` падает, если инсталлер фичи не зарегистрирован.

## 5. DI-правила
- Обычные классы (сервисы, презентеры, стейты, фабрики): зависимости только параметрами конструктора в `private readonly` полях. `[Inject]` на полях не используем.
- MonoBehaviour: `[Inject] public void Construct(...)` (сейчас только `Bootstrapper`).
- MonoInstaller: только `[SerializeField]` конфигов и биндинги.
- Биндинг интерфейса: `Container.Bind<IX>().To<X>().AsSingle()`; несколько ролей: `Container.Bind(typeof(A), typeof(B)).To<X>().AsSingle()`.
- Все локальные переменные через `var`.
- В контейнер биндим только конфиги, сервисы, фабрики и подобные сущности, не данные (модели, состояние выбора и т.п.). Состояние, нужное только пока открыта панель, храним полем в презентере (презентер создаётся заново при каждом открытии).

## 6. Флоу запуска
`Bootstrapper` -> `BootstrapState` -> `LoadingSaveState` -> (сейв есть) `LoadingAssetsState` | (нет) `SettingPersistentWithoutSaveState` -> `LoadingAssetsState` -> `OpeningSessionState` -> `PlayingSessionState`.

`GlobalStateMachine` биндится в контейнере (`ProjectInstaller`), `Bootstrapper` только входит в первое состояние.

| Состояние | Что делает |
|---|---|
| `BootstrapState` | `IUIPanelsService.Init()`, `Init()` всех `IInitializableService`, затем `LoadingSaveState` |
| `LoadingSaveState` | читает сейв, мигрирует, раздаёт `ISaveReader`; о стартовом состоянии не знает |
| `SettingPersistentWithoutSaveState` | выставляет стартовое состояние: баланс по конфигу, пустой инвентарь; о сейвах не знает; затем `LoadingAssetsState` |
| `LoadingAssetsState` | `LoadAssets()` всех `IAssetsLoader` параллельно, затем `OpeningSessionState`; реализаций `IAssetsLoader` сейчас нет (контент грузится по требованию через `IContentLoader`), состояние проходит мгновенно |
| `OpeningSessionState` | грузит сцену по Addressables-адресу из `ProjectKernelConfig` (`RuntimeScene`), открывает `GameHubPanel` |
| `PlayingSessionState` | включает автосейв |
| `ResettingProgressState` | выключает автосейв и ждёт записи, удаляет сейв, закрывает хаб, затем `CleaningSessionState` |
| `CleaningSessionState` | `ReleaseAssets()` всех `IAssetsLoader`, затем `LoadingSaveState` |

## 7. Кодстайл
Форматирование и нейминг: `.editorconfig` (Rider). Не выражаемые в нём правила:
- Обработчики событий называем `XxxHandle`.
- Bool и null только явным сравнением: `== true`, `== false`, `!= null`, `== null`. Нельзя `!x`, `if (obj)`, `if (flag)`.
- Без комментариев и закомментированного кода.
- Без сокращений слов (`button`, не `btn`; `index`, не `idx`). Исключения: id, sum, avg, min, max, UI, URL.
- Без защитных null-проверок там, где null невалиден (пусть падает `NullReferenceException`); без `ArgumentNullException` для параметров. Проверка допустима, где null нормален (опциональное значение, `TryGet`); `target?.Do()` допустим.
- Без магических чисел для настраиваемых значений (скорость, длительность, порог): выноси в конфиг/`[SerializeField]`. Константы формул (`0.5f`, `1f`, `2f * Mathf.PI`) оставляем.
- Статические методы только в статических классах; в нестатическом классе не объявляем.
- Пустая строка между смысловыми блоками; без однострочных «схлопываний» ради краткости.
- Общую логику, не привязанную к фиче (математика, коллекции, лейаут), выносим в `Shared/Tools` (тулы, экстеншены), а не во вспомогательные классы фичи.
- UI-раскладка: компонентами Unity Layout; своя логика лейаута в коде только для того, что Unity Layout сделать не может (подробно в `UI_DESIGN.md` §8.1).
- Приоритет источников стиля: `.codestyle/DECISIONS.md` (если есть), затем соседние файлы, затем чаще встречающийся стиль.

## 8. Тесты
- Unity Test Framework, EditMode. Расположение: `<Сборка>/Tests/EditMode/<Сборка>.Tests.EditMode.asmdef` (скопируй существующий: `includePlatforms: Editor`, `UNITY_INCLUDE_TESTS`, `nunit.framework.dll`). Исключение: `Features/RemoteConfigs/Editor/Tests/`.
- Имена: класс `<Type>Tests`, метод `Method_Condition_ExpectedResult`.
- NSubstitute НЕ используем: не грузится в этой версии Unity (Castle.Core требует `System.Diagnostics.EventLog`). Пиши ручные фейки в папке теста (`FakeAssetsLoader`, `FakeUIPanelsService`).
- Фейковые MonoBehaviour нельзя `AddComponent` из editor-сборки теста: `PanelPresenterFactoryTests` берёт `FormatterServices.GetUninitializedObject`, фабрике нужен только тип.
- ScriptableObject с private `[SerializeField]` заполняем через `SerializedObject` (пример: `Assets/Game/Features/Skins/Tests/EditMode/SkinsGlobalSettingsConfigBuilder.cs`).
- Покрыто (сейвы): Saves (`SaveMigrator`, `WalletSave`/`InventorySave`, `FileSaveStorage`, `SaveService`, `AutoSaver`), Kernel (`LoadingSaveState`, `SettingPersistentWithoutSaveState`, `ResettingProgressState`), `SkinFactory.Restore`.
- Покрыто: Wallet, Inventory (`InventoryService`: пакетные `AddRange`/`RemoveRange`/`Replace`/`Clear` шлют один `Changed` (`InventoryChange`), возвращаемый список не совпадает с payload события, `SkinSellService`, `SelectedSkinsBuffer`, `SkinPickerModel`: сортировка, фильтры, страницы, якорь при ресайзе, авто-фильтр редкости), `GridCapacity`, `SkinFactory`, Shared (`IntRange`, математика, `Money`/`MoneyMath`, коллекции, `Base64UrlTools`, `JsonStringTools`, `JsonReader`, `RsaKeyTools`), Clicker (`ClickerService`), Upgrade (`UpgradeService`: список целей, несколько входов, шанс с доплатой и потолок `MaxChance`, максимум доплаты, списание и `Rejected`, бросок, один `Changed` на успех и провал), Contracts (`ContractService`: допуск входов, шансы исходов, исполнение одним `Changed`), OthersDrop (`OthersDropGenerator`: вес кейса 1/цена, веса скинов кейса, пропуск бесплатных кейсов, карта строится один раз, порог цены: отсев скинов и кейсов без шанса, доля веса, переброс, лимит попыток, строгое «больше»), `InkCanvas`, коллекции скинов (`SkinCollectionsMapper`/`Applier`), Kernel (`PanelPresenterFactory`, состояния, `ProjectContext`), `RemoteConfigsData`, экспорт скинов в таблицу (сборка строк, слияние, CSV, JWT, запросы и порядок вызовов Google Sheets API через фейковый `IHttpSender`), импорт конфигов (`RemoteConfigsImporter`: порядок страниц, ошибки загрузки; неизвестные скины в кейсах; когда предлагать удаление скинов, которых нет в таблице, и их отбор), планирование иконок скинов (маппинг id и фаз Doppler, папки оружия, режимы, имена файлов), экономика кейсов (`SkinValueSampler`, `CaseStatsCalculator`, `RarityOddsWeighting`, `CasePriceCalculator`, строки страницы Cases и round-trip через `CasesSheetParser`, guard чужих кейсов и отказ без записи через `CasesSheetUploader` с фейковым `IHttpSender`, сверка аналитики с Monte-Carlo `SkinFactory`), `ContentLoader` (одна загрузка на ключ, счётчик хендлов, кеш по бюджету: LRU-выгрузка, группа по `AssetGuid`, дедупликация владельца памяти, размер по умолчанию, ошибки не кешируются; синхронное завершение, бросок `Begin`, ошибка загрузки), `TextureContentSizeEstimator`, `ContentImageBinding` (показ, перепривязка, активация/деактивация, отложенная активация `MarkActivationPending`/`Tick`).
- Пробелы: `CaseSpinSubPanelPresenter`, `CaseSpinSubPanel`, `HorizontalSlotMachine` (кроме `SlotRevealLayout`), `SkinSlot`, `StickyBottom` (только проверка в play mode и по скриншотам), презентеры Settings, WebGL-синк IndexedDB (`SaveSync.jslib`), `SkinPicker`/`SkinPickerController`/`SkinPickerDropdown`, `SkinsDatabaseService` (кроме индексов `GetByPriceOverlap`/`GetByCollectionAndRarity`, см. `SkinsDatabaseServiceTests`), `CasesDatabaseService` (кроме сортировки по цене), презентеры (в т.ч. `UpgradeSubPanelPresenter`, `ContractSubPanelPresenter`), `UpgradeExtraMoneyInput`, `SignaturePad`, PlayMode, IO-часть `SkinIconsRunner` (загрузка, импорт, Addressables), окно и правка ассетов `Tools/Case Editor` (`CaseConfigEditing`), удаление ассетов в `MissingSkinsRemover.Remove` и диалог импорта, `LoadingIndicator`, `AddressablesContentAssetSource`, память в play mode (выгрузка бандлов проверялась вручную в режиме Use Existing Build).
- Покрыто (UI-редизайн): `SlicedImagesTests` (все UI-префабы без искажённого 9-slice), `SlicedSpriteMathTests`, `UiSpritePainterTests`, `SkinCardDataFactoryTests` (поля данных, износ, громкость, отделка), `SkinFinishRulesTests`, `SkinRevealSessionTests` (продажи, лучший дроп, `SellUnsold`: только продаваемые, суммы), `UiThemeAssetTests`; `CaseDropsResultTests` удалён вместе с типом. Спин кейса: `SlotRevealLayoutTests` (размеры раскрытия, `Features.SlotMachine.Tests.EditMode`), `ScrollTargetMathTests`, `ReelWindowMathTests` (`Shared`), `CaseSpinConfigTests` (`GetSpinScale`). Пробелы: `SkinCard`, `SkinRevealPanel` и эффекты (проверка скриншотами по `UI_DESIGN.md` §10).
- Покрыто также: Cases (`CaseOpeningService`: цена, точный баланс на 5, отказ без изменений, один `Changed`, веса), `EntityId` (равенство, хэш, round-trip строки и JSON, контракт наследников), целостность id в контенте (`SkinsContentIdsTests`, `CasesContentIdsTests`).
- Тесты в `*/Tests/` часть проекта и не удаляются перед коммитом; удаляются только временные проверочные тесты агента.

## 9. Подводные камни
- Переносить файл только вместе с `.meta` (`git mv`); папку: папка + `<папка>.meta`. GUID не терять.
- Группы атласов в Addressables: один атлас = один бандл (`BundleMode = Pack Separately`), иначе выгрузка атласа не освобождает память, пока загружен общий бандл. `Tools/Sprite Atlases/Rebuild` выставляет режим новым и существующим группам атласов (`SpriteAtlasesBuilder.FindOrCreateGroup`).
- Неудачная загрузка контента пишет в консоль две строки: ошибку самого Addressables и наш `LogWarning` «Content load failed: <ключ>».
- `CasesSubPanel` не пересобирает каталог при том же наборе кейсов: вью сохраняют свои `ContentImageSource`, и это корректно только потому, что `IContentLoader` синглтон (источник ссылается на тот же загрузчик при каждом открытии презентера).
- Никогда не двигай файлы при открытом редакторе (Unity пересоздаёт `.meta`, держит `Temp/`).
- `Editor Remote Configs Data.asset` (папка `Features/RemoteConfigs/Editor/Content`) хранит имена типов (`ClassTypeReference`: `ns`, `asm`, `classRef`). Переименование/перенос типа RemoteConfigs или смена namespace требует правки ассета; ловит `RemoteConfigsDataTests`.
- Сцена грузится по Addressables-адресу `RuntimeScene` (`ProjectKernelConfig`); адрес не менять.
- Записи Addressables для папок текстур ссылаются на GUID папок; при переносе папки сохраняй `.meta`.
- `.sln`, `.csproj`, `.idea` в `.gitignore`; их не правим и не коммитим.
- `GameHubPanel` имеет сериализованное поле с опечаткой `_inventoryButonl`: переименовывай только с `[FormerlySerializedAs]`. Баланс показывает `_softCurrencyCounter` (`NumberCounter`).
- `RubikBold/Medium SDF` динамические: после play-сессий в них появляются новые глифы, этот шум не коммить.
- Визуальные значения берём из `UiTheme.asset` (эталон, совпадает с подобранными значениями в `UI_DESIGN.md` §1), правила в `UI_DESIGN.md`. Префабы правим только через `PrefabUtility` (editor открыт).
- Тип не должен называться как сегмент `Features.<Имя>` (класс `Wallet` внутри `Features.Wallet` перекрывается namespace). Снаружи фичи внедряй только `IWallet<Money>` (`SoftCurrencyWallet` биндится как `IWallet<Money>`); при конфликте пиши `Services.Wallet`.
- `Kernel.asmdef` ссылается на все фичи; новая фича без записи в `ProjectContext` не получит биндинги.
- Мультиоткрытие кейсов: диапазон x1–x5 и задержка каскада в `CaseSpinConfig.asset` (`Features/Cases/Content/Configs`), выбранный множитель живёт полем в `CaseSpinSubPanelPresenter`. Открытие целиком в `Features.Cases.Services.ICaseOpeningService` (`GetTotalPrice`, `CanOpen`, `TryOpen`): проверка баланса, создание всех скинов (веса кейса через `IRandomSource`), одно списание `цена × N`, один `IInventoryService.AddRange`; при нехватке денег ничего не меняется. Презентер крутит ленты по `skins[i].ConfigId`, после остановки всех лент шлёт `ISkinRevealNotifier.Notify` (поэтому LIVE DROPS не спойлерит рулетку) и раскрывает выигрышные плашки; повторный OPEN прямо с раскрытых плашек (плавное затухание лент, пересборка), OPEN AGAIN нет.
- Плашки ленты спина без активных `RectMask2D`: каждая маска на движущемся контенте пересчитывает клип и отсечение детей каждый кадр (было ~480 масок при x5). `Finish` в `SkinSlot` включается только в `ShowDetails`, полоса редкости `SkinCardSlot` — спрайт `RoundedStripBottom12` (нижние 4 px `RoundedRect12`, граница только по бокам) вместо маски. Иконки скинов кейса держит `CaseSpinSubPanelPresenter` (`ContentHandle` на время панели), иначе переиспользуемая плашка показывает индикатор загрузки на скорости.
- Дропдауны `SkinPicker` рисуются на своём канвасе поверх всего: хост, блокирующий ввод или открывающий модалку, обязан вызвать `SkinPicker.CloseDropdowns()` / `SkinPickerController.CloseDropdowns()` (Апгрейд и Контракты делают это в `SetInputBlocked(true)`, `ShowSignature` и перед ревилом).
- LIVE DROPS: перерасчёт раскладки зависит от `AdvancedLayoutGroup.RecalculateLayout`, которую `OthersDropBar` вызывает по имени через `SendMessage` (плагин в `Assets/Plugins` компилируется в firstpass, сослаться нельзя); при переименовании метода лента снова встанет (пул переиспользует карточки без смены размеров).
- Выбор скинов из инвентаря (Инвентарь, Апгрейд, Контракты) только через `SkinPicker` + `SkinPickerController`; свои сетки `SkinCard` в панелях не заводим. Выделение не зависит от страницы и фильтра; Select all в Инвентаре берёт всё, что прошло фильтр. В Контрактах первый вход ставит авто-фильтр редкости, пустой контракт его снимает, если игрок не менял редкость вручную.
- Обмен скинов в инвентаре (апгрейд, контракт: убрать входы и добавить результат) только через `IInventoryService.Replace(removed, added)`: одно событие `Changed` с обеими сторонами (`Removed` = реально удалённые). `RemoveRange`/`Replace` возвращают read-only копию, а не payload события.
- Продажа скинов только через `Features.Inventory.Services.ISkinSellService` (`Sell`, `SellAll`, `GetSellPrice`): любая показанная цена продажи (карточки и итоги `SkinReveal`, SELL инвентаря, попап) берётся из `GetSellPrice`, поэтому показанное == зачисленное. Тесты: `SkinSellServiceTests`, `SkinConfigTests` (`WeaponName`), `SkinRevealSessionTests`.
- Один способ показать скин: `SkinCard` + `SkinCardData` из `ISkinCardDataFactory` (исключение: лента LIVE DROPS, `OthersDropItem` на тех же `SkinCardData`) (презентер данные не собирает, своих вью скина нет; `SkinView`, `SkinPresentation`/`CreatePresentation`, `ContractResultView`, `_showWear` удалены). Экран результата `SkinReveal` только для успешного апгрейда и контракта (открытие `OpenWithPayload<SkinRevealPanel, SkinRevealRequest>`); `DropResultCard`, `DropsTotalBar`, `CaseDropsResult`, `SkinRevealRepeat`, `SkinRevealKind.CaseDrop` удалены. Кейс: ленты (`SkinCardSlot` в `SkinSlot`) крутятся, когда остановились все, выигрышные плашки растут и показывают инфо, SELL и SELL ALL (N > 1) прямо в ленте; продажи через `SkinRevealSession` + `ISkinSellService`, повтор кнопкой OPEN (активна по балансу, пересчёт при его изменении). Провал апгрейда остаётся в панели («LOST»), без ревила.
- Id сущностей: только типизированные `EntityId` по `IDS.md` (формат `Entity_Variant`). `QGuid` и `IdentifiedScriptableObject` не используем. В Unity 6.3 есть `UnityEngine.EntityId`: при `using UnityEngine;` наш базовый тип подключай алиасом `using EntityId = Shared.Identifiers.EntityId;`.
- Цвет кейса (`CaseConfig.ContextData.AccentColor`) заполняется только `Tools/Cases/Fill Accent Colors`, импорт его не трогает, `Tools/Case Editor` пересчитывает его при смене иконки (`CaseAccentColorsFiller.FillSingle`); после импорта новых кейсов запусти инструмент снова, иначе плитка будет в нейтральном запасном цвете. Ручная правка цвета в инспекторе допустима, но повторный запуск её перезапишет.
- Коллекции скинов (`SkinConfig.Collection`) заполняются только инструментом `Tools/Skin Collections`; после импорта новых скинов запусти его снова, иначе новые скины не попадут в контракты.
- Импорт удаляет ассеты скинов, которых нет на странице Skins, только после подтверждения в диалоге (`MissingSkinsRemovalPolicy`/`MissingSkinsRemover`, потом `AllSkinsConfig.Collect`); диалог не показывается при ошибках импорта или если «пропавших» больше 10% существующих скинов (`MaxMissingSkinsShare`); скины, которые ещё лежат в кейсах, не удаляются и перечисляются как оставленные; удаление только внутри папки скинов страницы. `AllSkinsConfig` — источник скинов для апгрейда и контрактов, устаревшие ассеты в нём попадают в игру.
- Ножи и перчатки: экспортёр таблицы ставит им `RareSpecial` по категории (`_categoryRarityMappings` в `SkinsSheetExportConfig.asset`), цены ищет по полному имени со «★», ванильный нож без износа получает id `<Нож>_Vanilla`. Коллекций у них нет (в контракты не попадают). В кейсах с другими редкостями (кейсы CS, тематические) они лежат с общим шансом 0.26%, отдельные кейсы ножей — в категории `Knives & Gloves`.
- Кейсы: источник правды — страница Cases таблицы (`Id,Name,Price,SkinId,Weight`, запятая как десятичный разделитель). Правки кейсов в `Tools/Case Editor` пушь кнопкой «Push cases to sheet», иначе следующий импорт их откатит. Иконки кейсов лежат в `Cases/Content/Textures` (папка адресуемая целиком). Пул (134 кейса, 7 категорий в `AllCasesConfig`; внутри категории игра сортирует кейсы по цене в `CasesDatabaseService.AllCases`, порядок в ассете не важен) и кривая RTP от цены описаны в `BALANCE.md` §5–6; кейсы CS повторяют официальный состав из CSGO-API (`crates.json`). Case Editor знает один целевой RTP, при ручной правке бери цель по кривой.
- Иконки скинов и кейсов: PNG не адресуемые, в Addressables лежат только атласы (группа `SkinIcons`: атлас на каждую папку оружия в `Skins/Content/Atlases` (63 атласа, имя = папка, `_atlasPerSubfolder` включён в `SpriteAtlasesConfig.asset`); иконки скинов и кейсов на старте не грузятся (в т.ч. атлас кейсов): вью показывают их через `AsyncImage`, источник `ContentImageSource` даёт только `ISkinCardDataFactory.CreateIconSource(SkinConfig)`, атлас, который больше никто не показывает, остаётся в кеше `IContentLoader` и выгружается по бюджету; `CaseIcons`: `Cases/Content/Atlases/Cases`; сцена в группе `Scenes`). `SpriteSource` в `SkinConfig`/`CaseConfig` — `AssetReferenceAtlasedSprite` (атлас + спрайт из выпадающего списка; в коде создаётся через `AtlasedSpriteReferences.Create`, любые иконки показывает `AsyncImage` через `IContentLoader`; иконку кейса собирает `CasesSubPanelPresenter` как `ContentImageSource`); путь к PNG в editor-коде получай через `AtlasedSpriteReferences.GetSpritePath`, не через `AssetGUID`. Для WebGL иконки урезаются импортером до 256 (`Max Size`), атлас — DXT5 Crunched. Атлас пакует папку целиком: новые иконки в существующей папке попадают сами, для новой папки оружия запусти `Tools/Sprite Atlases/Rebuild` (`Tools/Skin Icons` делает это сам). После пересборки Rebuild перепривязывает ссылки, чей атлас больше не пакует спрайт, к атласу, который его пакует (реализации `ISpriteReferencesRelinker` находятся через `TypeCache`; для скинов `SkinIconsRelinker`). Дублей `imgi_*` (старые рендеры) больше нет, не возвращай их.
- WebGL: define `UNITASK_DOTWEEN_SUPPORT` нужен и для WebGL (без него QCore.UI не компилируется). Билд: сначала Addressables (`BuildAddressablesWithPlayerBuild` выключен), потом плеер в `Builds/WebGL`. Публикация на play.unity.com через `Publish/WebGL Project` (лимит архива 200 МБ: не клади другие билды в ту же папку).
- Новая часть сохраняемого состояния: поле в `GameSaveData` + адаптер в `Features.Saves/Services/Sections` + биндинг в `SavesInstaller`; фичи о сейвах не знают. Смена формата до продакшн-релиза: меняем формат напрямую, без `ISaveMigration` и без повышения `SaveFormat.CurrentVersion`, старый несовместимый сейв = новый игрок (`ARCHITECTURE.md` §6). После релиза: `ISaveMigration` (FromVersion -> +1) и повышение `SaveFormat.CurrentVersion`.
- Файлы сейва `save.json`/`save.bak`/`save.tmp` в `persistentDataPath`. Непригодный сейв = новый игрок (перезапишется). Сохранения при паузе/выходе нет by design. Автосейв 5 с, инвентарь пишется сразу, чекпоинт при смене вкладки. Каждый сброс оставляет неактивный старый экземпляр GameHub (известное ограничение QCore).

## 10. Рабочие правила
- Коммит только после явного подтверждения в чате. Перед коммитом показывай список файлов; спрашивай: «Сделать коммит?».
- Один коммит = одна логически завершённая задача.
- Сначала переиспользуй существующие модули, системы и сущности, при необходимости расширяй их под частный случай; новый модуль только для новой ответственности (`ARCHITECTURE.md` §2).
- Крупные задачи: план в `docs/superpowers/plans/`, выполнение сабагентами (исполнитель + ревьюер на задачу).
- Решения о подходах, архитектуре, конвенциях и важных особенностях записывай в `.md` сам, сразу, без напоминания пользователя (`ARCHITECTURE.md` §9).
- Перед коммитом удали планы, заметки, черновики (`docs/superpowers/**`, `.md` планирования) и временные тесты. Тесты в `*/Tests/` остаются.
- В сообщении коммита нет упоминаний агента, `Co-Authored-By`, «Generated with».
- Файлы, изменённые пользователем до задачи (`ProjectSettings/*`, `Packages/*`, `RenderingSettings/*`), не трогай и не включай в коммит без решения пользователя.
- Unity-редактор должен быть закрыт на время batchmode-команд.
- Экономия контекста: `.prefab`, `.unity`, `.meta`, `.asset` целиком не читаем, только grep/`sed -n` по нужному месту; карта проекта — этот файл, по репозиторию вслепую не бродим. Субагенты по умолчанию на Haiku (`.claude/settings.json`), сложное — явным `model`.

## 11. Команды
Закрой редактор. Задай переменные (`$TMPDIR_AGENT` любая временная папка вне проекта):
```bash
UNITY="/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity"
TMPDIR_AGENT="/tmp/opencase"; mkdir -p "$TMPDIR_AGENT"
```
Компиляция (вывод grep должен быть пустым):
```bash
"$UNITY" -batchmode -nographics -quit -projectPath "$PWD" -logFile "$TMPDIR_AGENT/compile.log"; grep -E "error CS|Scripts have compiler errors" "$TMPDIR_AGENT/compile.log"
```
Тесты EditMode (`result="Passed"`, `failed="0"`):
```bash
"$UNITY" -batchmode -nographics -projectPath "$PWD" -runTests -testPlatform EditMode -testResults "$TMPDIR_AGENT/results.xml" -logFile "$TMPDIR_AGENT/tests.log"; grep -o '<test-run[^>]*>' "$TMPDIR_AGENT/results.xml"
```
Один тест: добавь `-testFilter "<полное.имя.Класса>"`. Логи: `$TMPDIR_AGENT/*.log`.
Битые ссылки: `grep -rn "m_Script: {fileID: 0}" Assets/Game Assets/Scenes` -> пусто.

## 12. Unity MCP
- Пакет `com.coplaydev.unity-mcp`. Сервер стартует вместе с редактором: `http://localhost:8080/mcp`. `.mcp.json` в корне репо регистрирует его для Claude Code как `UnityMCP`.
- Нужен `uvx` в PATH (поставлен через pip, симлинк в `/usr/local/bin`).
- Редактор должен быть в фокусе для скриншотов и анимаций: без фокуса player loop не тикает, кадры чёрные.
- Пока редактор открыт, batchmode-команды недоступны (проект залочен): используй MCP `run_tests` и `read_console`. Если `run_tests` не стартует, запускай `TestRunnerApi` через `execute_code`.
- Перед правкой ассетов выходи из play mode.
