/// 持ち物の型と語彙。
[<AutoOpen>]
module BluePrompt.Appearance.Type.Belonging

open BluePrompt.Appearance.Vocabulary

/// 持ち物。手に持つものと、背負うものと、提げるもの。
/// danbooruは手に持っていることを`holding_book`のように書くが、
/// 持ち方は姿勢の話なので、何を持っているかだけを値にする。
[<Struct>]
type Belonging =
    | Gun
    | Handgun
    | Rifle
    | AssaultRifle
    | SniperRifle
    | SubmachineGun
    | MachineGun
    | Shotgun
    | Sword
    | Shield
    | Bag
    | Backpack
    | Randoseru
    | ShoulderBag
    | Handbag
    | Book
    | Phone
    | Tablet
    | Stylus
    | Megaphone
    | PomPoms
    | Handcuffs
    | Hose
    | Umbrella
    | HandFan
    | Broom
    | Tray
    | Cup
    | Food
    | Doughnut
    | Popsicle
    | BagOfChips
    | WalkieTalkie
    | SwimRing
    | Camera
    | Guitar
    | Drumsticks
    | Staff
    | Chopsticks
    | Nozzle
    | Pendulum
    | Instrument

let belonging: Vocabulary<Colored<Belonging>> =
    colored
    <| ofUnion (fun belonging ->
        match belonging with
        | Gun -> names "gun" [ "holding_gun"; "weapon"; "holding_weapon" ]
        | Handgun -> names "handgun" [ "holding_handgun"; "pistol" ]
        | Rifle -> names "rifle" [ "holding_rifle" ]
        | AssaultRifle -> names "assault_rifle" [ "holding_assault_rifle" ]
        | SniperRifle -> names "sniper_rifle" [ "holding_sniper_rifle" ]
        | SubmachineGun -> names "submachine_gun" [ "holding_submachine_gun" ]
        | MachineGun -> names "machine_gun" [ "holding_machine_gun" ]
        | Shotgun -> names "shotgun" [ "holding_shotgun" ]
        | Sword -> names "sword" [ "holding_sword" ]
        | Shield -> names "shield" [ "holding_shield" ]
        | Bag -> names "bag" [ "holding_bag" ]
        | Backpack -> names "backpack" []
        | Randoseru -> names "randoseru" []
        | ShoulderBag -> names "shoulder_bag" []
        | Handbag -> names "handbag" []
        | Book -> names "book" [ "holding_book" ]
        | Phone -> names "phone" [ "holding_phone"; "cellphone"; "smartphone" ]
        | Tablet -> names "tablet_pc" [ "holding_tablet_pc"; "tablet" ]
        | Stylus -> names "stylus" [ "holding_stylus" ]
        | Megaphone -> names "megaphone" [ "holding_megaphone" ]
        | PomPoms -> names "pom_poms" [ "holding_pom_poms"; "pom_pom_(cheerleading)" ]
        | Handcuffs -> names "handcuffs" [ "holding_handcuffs" ]
        | Hose -> names "hose" [ "holding_hose" ]
        | Umbrella -> names "umbrella" [ "holding_umbrella" ]
        | HandFan -> names "hand_fan" [ "holding_fan"; "folding_fan" ]
        | Broom -> names "broom" [ "holding_broom" ]
        | Tray -> names "tray" [ "holding_tray" ]
        | Cup -> names "cup" [ "holding_cup" ]
        | Food -> names "food" [ "holding_food" ]
        | Doughnut -> names "doughnut" [ "donut" ]
        | Popsicle -> names "popsicle" [ "holding_popsicle" ]
        | BagOfChips -> names "bag_of_chips" [ "potato_chips"; "chips_(food)" ]
        | WalkieTalkie -> names "walkie-talkie" []
        | SwimRing -> names "swim_ring" [ "innertube" ]
        | Camera -> names "camera" [ "holding_camera" ]
        | Guitar -> names "guitar" []
        | Drumsticks -> names "drumsticks" []
        | Staff -> names "staff" [ "holding_staff" ]
        | Chopsticks -> names "chopsticks" [ "holding_chopsticks" ]
        | Nozzle -> names "nozzle" []
        | Pendulum -> names "pendulum" []
        | Instrument -> names "instrument" [])

/// 持ち物の上位グラフ。
/// Gunは`weapon`も読むが、それはこの作品の武器が銃だという読み替えなので、
/// danbooruの`sword`から`weapon`への含意は、剣から銃への辺にしない。
/// DoughnutとBagOfChipsは、別の表記の`donut`と`chips_(food)`が`food`を含意している。
let belongingHypernymy: Hypernymy<Belonging> =
    hypernymy
        { Danbooru =
            hypernymGraph
                [ Gun, [ Handgun; Rifle; SubmachineGun; MachineGun; Shotgun ]
                  Rifle, [ AssaultRifle; SniperRifle ]
                  Bag, [ Backpack; ShoulderBag; Handbag ]
                  Backpack, [ Randoseru ]
                  Food, [ Doughnut; Popsicle; BagOfChips ]
                  Instrument, [ Guitar ] ]
          General = unrelated
          Ambiguous = unrelated }
