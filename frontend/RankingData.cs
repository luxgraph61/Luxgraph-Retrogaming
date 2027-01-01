using System.Collections.Generic;

// Order is editorial. Each row is genre, display title and optional aliases.
public static class RankingData {
 public static readonly Dictionary<string,string> Lists=new Dictionary<string,string>{
 {"nes",@"P Super Mario Bros. 3
A The Legend of Zelda
P Super Mario Bros.
P Mega Man 2
A Metroid
P Castlevania III: Dracula's Curse|Castlevania 3
S Contra|Probotector
R Final Fantasy
Q Tetris
B Mike Tyson's Punch-Out!!|Punch-Out!!
P Kirby's Adventure
P DuckTales
A Zelda II: The Adventure of Link|Zelda II
P Super Mario Bros. 2
P Ninja Gaiden|Shadow Warriors
P Castlevania
R Dragon Warrior III|Dragon Quest III
Q Dr. Mario
B Double Dragon II: The Revenge
P Mega Man 3
A Crystalis
G Excitebike
P Chip 'n Dale Rescue Rangers
Q Bubble Bobble
T Tecmo Super Bowl"},
 {"snes",@"A The Legend of Zelda: A Link to the Past|Zelda A Link to the Past
P Super Mario World
A Super Metroid
R Chrono Trigger
R Final Fantasy VI|Final Fantasy III
G Super Mario Kart
P Super Mario World 2: Yoshi's Island|Yoshi's Island
P Donkey Kong Country 2: Diddy's Kong Quest|Donkey Kong Country 2
B Street Fighter II Turbo|Street Fighter II Turbo Hyper Fighting
R EarthBound
P Donkey Kong Country
R Secret of Mana
P Mega Man X
G F-Zero
P Super Castlevania IV
S Contra III: The Alien Wars|Super Probotector Alien Rebels
S Star Fox|Starwing
R Super Mario RPG: Legend of the Seven Stars
P Super Mario All-Stars
P Super Ghouls 'n Ghosts
P Kirby Super Star|Kirby's Fun Pak
B Teenage Mutant Ninja Turtles IV: Turtles in Time
Q Super Bomberman
S Super R-Type
T International Superstar Soccer Deluxe"},
 {"megadrive",@"P Sonic the Hedgehog 2|Sonic 2
B Streets of Rage 2|Bare Knuckle II
P Sonic the Hedgehog|Sonic 1
S Gunstar Heroes
R Phantasy Star IV|Phantasy Star IV The End of the Millennium
P Sonic the Hedgehog 3|Sonic 3
P Sonic & Knuckles
P Disney's Aladdin|Aladdin
P Shinobi III: Return of the Ninja Master
G Road Rash II|Road Rash 2
G OutRun
P Castle of Illusion Starring Mickey Mouse|Castle of Illusion
A The Story of Thor|Beyond Oasis
B Golden Axe
S Thunder Force IV|Lightening Force Quest for the Darkstar
P The Revenge of Shinobi
R Shining Force II
P Earthworm Jim
G Micro Machines 2: Turbo Tournament
P Ristar
T NHL '94
A Ecco the Dolphin
A Landstalker|Landstalker The Treasures of King Nole
B Street Fighter II': Special Champion Edition
G Super Hang-On"},
 {"mastersystem",@"P Sonic the Hedgehog
A Wonder Boy III: The Dragon's Trap|Wonder Boy III
R Phantasy Star
P Alex Kidd in Miracle World
P Castle of Illusion Starring Mickey Mouse|Castle of Illusion
P Land of Illusion Starring Mickey Mouse
P Sonic the Hedgehog 2
P Shinobi
S R-Type
G OutRun
P Wonder Boy
P Wonder Boy in Monster Land
A Golden Axe Warrior
S Power Strike II
S Fantasy Zone
P Asterix
P Psycho Fox
P Master of Darkness
P The Lucky Dime Caper Starring Donald Duck|The Lucky Dime Caper
P Deep Duck Trouble Starring Donald Duck|Deep Duck Trouble
G Hang-On
P Alex Kidd in Shinobi World
B Streets of Rage
S Space Harrier
Q Columns"},
 {"n64",@"A The Legend of Zelda: Ocarina of Time|Zelda Ocarina of Time
P Super Mario 64
S GoldenEye 007|GoldenEye
G Mario Kart 64
A The Legend of Zelda: Majora's Mask|Zelda Majora's Mask
P Banjo-Kazooie
S Perfect Dark
S Star Fox 64|Lylat Wars
B Super Smash Bros.
G F-Zero X
G Diddy Kong Racing
G Wave Race 64
R Paper Mario
P Conker's Bad Fur Day
P Donkey Kong 64
P Banjo-Tooie
T 1080° Snowboarding
S Turok: Dinosaur Hunter
G Star Wars Episode I: Racer
T Mario Tennis
A Resident Evil 2
S Star Wars: Rogue Squadron
P Kirby 64: The Crystal Shards
T Tony Hawk's Pro Skater 2
Q Pokémon Puzzle League"},
 {"gamecube",@"A Metroid Prime
A The Legend of Zelda: The Wind Waker
B Super Smash Bros. Melee
A Resident Evil 4
G Mario Kart: Double Dash!!
P Super Mario Sunshine
G F-Zero GX
R Paper Mario: The Thousand-Year Door
A Luigi's Mansion
A The Legend of Zelda: Twilight Princess
A Resident Evil
L Animal Crossing
L Pikmin 2
B Soulcalibur II
Q Super Monkey Ball
S Star Wars Rogue Squadron II: Rogue Leader
A Eternal Darkness: Sanity's Requiem
A Metroid Prime 2: Echoes
L Pikmin
R Tales of Symphonia
T Mario Power Tennis
G Wave Race: Blue Storm
A Beyond Good & Evil
S Ikaruga
P Viewtiful Joe"},
 {"ps1",@"A Metal Gear Solid
R Final Fantasy VII|Final Fantasy 7
A Castlevania: Symphony of the Night
A Resident Evil 2
G Gran Turismo 2
B Tekken 3
P Crash Bandicoot 3: Warped|Crash Bandicoot Warped
R Final Fantasy IX
G Crash Team Racing|CTR Crash Team Racing
A Tomb Raider
T Tony Hawk's Pro Skater 2
A Silent Hill
P Spyro the Dragon
G Gran Turismo
G Ridge Racer Type 4|R4 Ridge Racer Type 4
A Resident Evil|Bio Hazard
P Crash Bandicoot
R Final Fantasy VIII
P Oddworld: Abe's Oddysee
A Dino Crisis
G Wipeout 2097|Wipeout XL
P Klonoa: Door to Phantomile
R Suikoden II
A Tomb Raider II
T International Superstar Soccer Pro Evolution|ISS Pro Evolution"},
 {"ps2",@"A Grand Theft Auto: San Andreas|GTA San Andreas
A Shadow of the Colossus
A Metal Gear Solid 3: Snake Eater
R Final Fantasy X
G Gran Turismo 4
A God of War II
A Grand Theft Auto: Vice City|GTA Vice City
A Resident Evil 4
A Silent Hill 2
G Burnout 3: Takedown
B Tekken 5
A God of War
G Need for Speed: Underground 2|Underground2|NFS Underground 2
A Ico
T SSX Tricky
R Kingdom Hearts II
A Prince of Persia: The Sands of Time
P Ratchet & Clank
G Need for Speed: Most Wanted
A Metal Gear Solid 2: Sons of Liberty
G Gran Turismo 3: A-Spec
T Pro Evolution Soccer 6|PES 6
R Persona 4|Shin Megami Tensei Persona 4
P Jak and Daxter: The Precursor Legacy
G Need for Speed: Underground|Underground"},
 {"dreamcast",@"A Shenmue
B Soulcalibur
G Crazy Taxi
X Jet Set Radio|Jet Grind Radio
P Sonic Adventure
B Marvel vs. Capcom 2|Marvel vs. Capcom 2 New Age of Heroes
G Sega Rally 2|Sega Rally 2 Championship
A Shenmue II
T Virtua Tennis|Power Smash
S Ikaruga
G Daytona USA|Daytona USA 2001
R Skies of Arcadia
P Sonic Adventure 2
A Resident Evil Code: Veronica
B Power Stone 2
G Metropolis Street Racer|MSR Metropolis Street Racer
S The House of the Dead 2
B Street Fighter III: 3rd Strike|Street Fighter III 3rd Strike Fight for the Future
R Phantasy Star Online
G Crazy Taxi 2
S Rez
G San Francisco Rush 2049|San Fransico Rush|San Francisco Rush|San Fransisco Rush
B Dead or Alive 2
S Bangai-O
Q Mr. Driller"},
 {"pce",@"S R-Type|R-Type I
P Bonk's Adventure|PC Genjin
S Blazing Lazers|Gunhed
S Soldier Blade
P Bonk's Revenge|PC Genjin 2
Q Bomberman '94
S Super Star Soldier
A Neutopia
P The Legendary Axe
S Air Zonk
G Final Lap Twin
A Neutopia II
B Street Fighter II': Champion Edition
Q Devil's Crush|Devil Crash
P New Adventure Island
P Ninja Spirit
S Galaga '90|Galaga '88
G OutRun
S Parodius Da!
Q Bomberman '93
P Bonk 3: Bonk's Big Adventure
S Raiden
P The New Zealand Story
S Fantasy Zone
Q Alien Crush"},
 {"atari2600",@"P Pitfall!
S River Raid
A Adventure
S Space Invaders
X H.E.R.O.
S Yars' Revenge
S Missile Command
S Asteroids
Q Kaboom!
B Combat
P Pitfall II: Lost Caverns
G Enduro
Q Breakout
Q Ms. Pac-Man
S Centipede
Q Frogger
S Defender
Q Warlords
P Montezuma's Revenge
Q Q*bert
S Demon Attack
G Pole Position
T Ice Hockey
S Phoenix
Q Super Breakout"},
 {"dos",@"S Doom
A The Secret of Monkey Island|Monkey Island
P Prince of Persia
L Sid Meier's Civilization|Civilization
G Grand Prix 2|GP2
S Doom II: Hell on Earth|Doom II|Doom 2
A Monkey Island 2: LeChuck's Revenge|Monkey Island 2
Q Lemmings
L Dune II: The Building of a Dynasty|Dune II Battle for Arrakis|Dune 2
S Duke Nukem 3D
A Day of the Tentacle|Maniac Mansion Day of the Tentacle
S Wolfenstein 3D
L X-COM: UFO Defense|UFO Enemy Unknown
L SimCity 2000
S Quake
A Indiana Jones and the Fate of Atlantis
A Alone in the Dark
P Commander Keen 4: Secret of the Oracle|Commander Keen 4
G Stunts|4D Sports Driving
L Command & Conquer
S Wing Commander
A Another World|Out of This World
S Magic Carpet
G The Need for Speed|Road & Track Presents The Need for Speed
T Sensible World of Soccer"},
 {"amiga",@"P Turrican II: The Final Fight|Turrican 2|Turrican II
T Sensible World of Soccer
Q Lemmings|Lemming|lem1
A The Secret of Monkey Island|Monkey Island
G Lotus Turbo Challenge 2|Lotus 2
P Shadow of the Beast
L The Settlers
P Another World|Out of This World
G Super Cars II|Super Cars 2
P Flashback|Flashback The Quest for Identity
T Speedball 2: Brutal Deluxe|Speedball 2
L Cannon Fodder
S The Chaos Engine|Chaos Engine
A Indiana Jones and the Fate of Atlantis
S Xenon 2: Megablast|Xenon 2
L Populous
G Stunt Car Racer
T Kick Off 2
G Formula One Grand Prix|F1GP
P James Pond 2: Codename RoboCod|James Pond 2
S SWIV
A It Came from the Desert
P Zool
P Rainbow Islands
S Alien Breed"},
 {"c64",@"P Impossible Mission
A The Last Ninja|Last Ninja
B International Karate +|IK+
S Uridium
X Bruce Lee
Q Boulder Dash
P Mayhem in Monsterland
P The Great Giana Sisters|Great Giana Sisters
S Turrican II: The Final Fight|Turrican 2|Turrican II
A Maniac Mansion
A The Last Ninja 2|Last Ninja 2 Back with a Vengeance
S Wizball
S Paradroid
G Pitstop II|Pitstop 2
S Commando
T Summer Games
P Montezuma's Revenge
G Stunt Car Racer
T Winter Games
P Bubble Bobble
S Armalyte
A Zak McKracken and the Alien Mindbenders|Zak McKracken
G Buggy Boy
S R-Type
T California Games"},
 {"fbneo",@"B Street Fighter III: 3rd Strike|sfiii3
S Metal Slug 3|mslug3
B The King of Fighters '98|kof98
B Final Fight|ffight
B Marvel vs. Capcom|mvsc
S DoDonPachi|ddonpach
B Garou: Mark of the Wolves|garou
B Super Street Fighter II Turbo|ssf2t
S Metal Slug|mslug
B Samurai Shodown II|samsho2
B Cadillacs and Dinosaurs|dino
B The Punisher|punisher
S 1944: The Loop Master|1944
B Alien vs. Predator|avsp
G OutRun|outrun
P Ghouls 'n Ghosts|ghouls
B Golden Axe|goldnaxe
Q Puzzle Bobble|pbobblen
S Shock Troopers|shocktro
T Windjammers|wjammers
B Captain Commando|captcomm
T Neo Turf Masters|turfmast
S Progear|progear
P Bubble Bobble|bublbobl
B X-Men vs. Street Fighter|xmvsf"},
 {"model2",@"G Daytona USA|daytona
G Sega Rally Championship|srallyc
B Virtua Fighter 2|vf2
S The House of the Dead|hotd
S Virtua Cop 2|vcop2
S Virtua Cop|vcop
G Manx TT Super Bike|manxtt
B Fighting Vipers|fvipers
T Virtua Striker|vstriker
B Dead or Alive|doa"},
 {"model3",@"G Scud Race|scud|Sega Super GT
G Daytona USA 2: Battle on the Edge|daytona2
B Virtua Fighter 3|vf3
G Sega Rally 2|srally2
S Star Wars Trilogy Arcade|swtrilgy
S The Lost World: Jurassic Park|lostwsga
G Le Mans 24|lemans24
S The Ocean Hunter|oceanhun
B Fighting Vipers 2|fvipers2
T Virtua Striker 2|vs2"},
 {"naomi",@"B Marvel vs. Capcom 2|mvsc2
G Crazy Taxi|crzytaxi
T Virtua Tennis|vtennis
B Power Stone 2|pstone2
B Capcom vs. SNK|capsnk
B Dead or Alive 2 Millennium|doa2m
S Cannon Spike|cspike
B Project Justice|pjustic
G 18 Wheeler|18wheelr
S Giga Wing 2|gwing2"},
 {"naomi2",@"B Virtua Fighter 4 Evolution|vf4evo|vf4evoct
G Initial D Arcade Stage Ver. 3|initdv3e|initdv3j
T Beach Spikers|beachspi
T Virtua Striker 3|vstrik3|vstrik3c
G Club Kart|clubkrt
G Wild Riders|wldrider
B Virtua Fighter 4 Final Tuned|vf4tuned
G Initial D Arcade Stage|initd|initdexp
G The King of Route 66|kingrt66
T Soul Surfer|soulsurf"},
 {"atomiswave",@"S Metal Slug 6|mslug6
B The King of Fighters XI|kofxi
B Fist of the North Star|fotns
B NeoGeo Battle Coliseum|ngbc
B The Rumble Fish 2|rumblef2
B Samurai Shodown VI|samsptk
B Guilty Gear Isuka|ggisuka
S Dolphin Blue|dolphin
G Faster Than Speed|ftspeed
B Demolish Fist|demofist"}
 };
}
