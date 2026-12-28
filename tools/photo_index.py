"""Build a compressed, human-auditable reference index. Text inference is only needed at build time."""
from pathlib import Path
import argparse
import csv
import filecmp
import re
import numpy as np
import onnxruntime as ort
from tokenizers import Tokenizer
import shutil
from photo import edges
from PIL import Image

ROOT=Path(__file__).resolve().parents[1]
WORK=ROOT/'.work'
DEST=ROOT/'PhotoTool'
MODELS=DEST/'Models'
TEXT="""Shanghai|Shanghai Tower, Pudong, Shanghai, China|twisting cylindrical glass skyscraper next to the bottle opener tower in Lujiazui
SWFC|Shanghai World Financial Center, Shanghai, China|tall trapezoid opening at the top of a glass skyscraper, the bottle opener building
JinMao|Jin Mao Tower, Shanghai, China|silver skyscraper in Pudong with a straight lower shaft, fluted glass sides, short upper setbacks and a steel spire
Pearl|Oriental Pearl TV Tower, Shanghai, China|the tall communications tower with two big red spheres on the Huangpu River
Shard|The Shard, London, England|a pointed triangular glass skyscraper with a spiky crown near London Bridge
Clock|Big Ben and the Elizabeth Tower, London, England|clock tower of the Palace of Westminster on the river Thames
Gherkin|The Gherkin, 30 St Mary Axe, London, England|bullet shaped glass tower with a spiralling diamond pattern
Eiffel|Eiffel Tower in Paris, France|the enormous brown iron lattice arch tower with four splayed legs in Paris
Khufu|Great Pyramid of Khufu, Giza, Egypt|the tallest of the three ancient Egyptian pyramids near Cairo
Khafre|Pyramid of Khafre in Giza, Egypt|the Egyptian desert pyramid with surviving smooth pale casing at the top
Menkaure|Pyramid of Menkaure, Giza, Egypt|the smaller Egyptian pyramid with three tiny satellite pyramids at Giza
White|The White House in Washington DC, United States|the white presidential mansion with a flag and a columned neoclassical portico on a lawn
Pentagon|The Pentagon in Arlington, Virginia, near Washington DC|a vast five-sided low-rise building with five concentric pentagonal rings and an open grassy courtyard, seen from above
Apple|Apple Park headquarters in Cupertino, California|the huge circular ring shaped glass office campus with a solar roof and park inside
Obelisk|Washington Monument, National Mall, Washington DC|the slender white marble obelisk on the National Mall
ESB|Empire State Building in Manhattan, New York City|a stepped art deco skyscraper with a tall illuminated antenna in Midtown
WTC|One World Trade Center, Lower Manhattan, New York City|the single blue faceted glass Freedom Tower with a tall spire in Downtown Manhattan
Chrysler|Chrysler Building in New York City|art deco skyscraper with shiny stainless steel arched crown and triangular windows
VAB|NASA Vehicle Assembly Building, Kennedy Space Center, Florida|NASA giant rectangular rocket assembly hangar with tall doors and an American flag
Burj|Burj Khalifa in Dubai, United Arab Emirates|the tallest needle shaped stepped glass skyscraper in the world
Tokyo|Tokyo Tower in Tokyo, Japan|red and white steel lattice communications tower rising above Tokyo
Petronas|Petronas Twin Towers, Kuala Lumpur, Malaysia|matching silver tiered spires of twin skyscrapers joined by a skybridge
101|Taipei 101, Taipei, Taiwan|green tiered bamboo pagoda skyscraper with stacked flared sections
Canton|Canton Tower in Guangzhou, China|a twisted waist open lattice television tower by the Pearl River
PingAn|Ping An Finance Centre, Shenzhen, China|the tall tapered silver tower with pointed triangular crown in Futian
CN|CN Tower in Toronto, Canada|concrete observation tower with a round pod above the Lake Ontario waterfront
Needle|Seattle Space Needle in Washington State|a tripod tower with an iconic saucer shaped observation deck
Sands|Marina Bay Sands hotel in Singapore|three high rise hotel towers topped by a boat shaped skypark
Opera|Sydney Opera House in Australia|white overlapping sail shaped shells over Sydney Harbour
Colosseum|Roman Colosseum in Rome, Italy|ruins of the elliptical ancient Roman amphitheatre with arched stone walls
Taj|Taj Mahal in Agra, India|the white marble mausoleum with a central onion dome and four minarets
BOC|Bank of China Tower, Hong Kong|a Hong Kong skyscraper with diagonal silver cross braces and two antennae
Gate|Tiananmen Gate in Beijing, China|a traditional Chinese red gatehouse with a golden roof on Tiananmen Square
Basil|Saint Basil's Cathedral, Moscow, Russia|Russian red brick church with colorful patterned onion domes on Red Square
BeijingNest|Beijing National Stadium, Bird's Nest, Beijing, China|Olympic stadium wrapped in a chaotic lattice of steel beams
Wembley|Wembley Stadium in London, England|football stadium with a single large curved white arch across its roof
Allianz|Allianz Arena in Munich, Germany|a football stadium with a quilted inflatable diamond facade, home of Bayern Munich
Bernabeu|Santiago Bernabeu Stadium, Madrid, Spain|Real Madrid football stadium clad in horizontal silver metal strips
Maracana|Maracana Stadium in Rio de Janeiro, Brazil|a round white roofed football stadium in Rio
FNB|FNB Stadium or Soccer City, Johannesburg, South Africa|calabash pot shaped soccer stadium with a mottled orange facade
CapeStadium|Cape Town Stadium in South Africa|white fabric bowl football stadium between Table Mountain and the sea
JapanStadium|Japan National Stadium in Tokyo, Japan|Tokyo Olympic stadium with green vegetation and horizontal wooden eaves
Sail|Burj Al Arab hotel, Dubai|the curved white sail shaped hotel standing on a small island in Dubai
DubaiFrame|Dubai Frame in Dubai, United Arab Emirates|a huge golden rectangular picture frame in a park
Skytree|Tokyo Skytree, Tokyo, Japan|tall white lattice broadcasting tower with two circular viewing decks
Willis|Willis Tower, formerly Sears Tower, Chicago|black rectangular stepped block skyscraper with two white antennas
Hancock|John Hancock Center, Chicago|dark tapering rectangular skyscraper with large X shaped steel braces and twin antennae
Lotte|Lotte World Tower in Seoul, Korea|very tall tapered curved silver glass skyscraper with an open split top
Transamerica|Transamerica Pyramid, San Francisco|a tall narrow white pyramid shaped office tower in San Francisco
Umeda|Umeda Sky Building, Osaka, Japan|two metallic towers connected by an elevated bridge with a circular void
Merdeka|Merdeka 118, Kuala Lumpur, Malaysia|very tall angular faceted blue glass skyscraper with a long off center spire
Eureka|Eureka Tower, Melbourne, Australia|blue glass skyscraper with a golden crown and red stripe in Southbank
Gateway|Gateway Arch in Saint Louis, Missouri|a giant stainless steel arch beside the Mississippi River
Eye|London Eye, London, England|a large observation Ferris wheel next to the River Thames
Auckland|Sky Tower, Auckland, New Zealand|tall broadcast observation tower in the skyline of Auckland
Louvre|Louvre Pyramid in Paris, France|the low glass pyramid in the courtyard of the Louvre Museum
Atomium|Atomium in Brussels, Belgium|shiny spheres connected by steel tubes like a giant crystal
BerlinTV|Berlin TV Tower, Fernsehturm in Berlin, Germany|a tall concrete tower with a silver ball and red and white antenna
WTCClassic|original World Trade Center Twin Towers in New York before 2001|two identical square silver skyscrapers rising above Lower Manhattan in the 1990s
Vanderbilt|One Vanderbilt, Midtown Manhattan, New York City|a tapering blue glass skyscraper with offset stepped peaks and a slender spire beside Grand Central Terminal
Park432|432 Park Avenue, Manhattan, New York City|super tall slender white rectangular skyscraper with a regular grid of square windows and a flat top
CentralPark|Central Park Tower, Billionaires' Row, New York City|a very tall blue glass residential tower with a cantilever overlooking Central Park
Steinway|Steinway Tower, 111 West 57th Street, Manhattan, New York City|an exceptionally thin bronze and glass skyscraper stepping back to a feathered peak above Central Park
Rockefeller|30 Rockefeller Plaza, Rockefeller Center, New York City|the stepped limestone Art Deco skyscraper behind the Rockefeller Center skating rink and Christmas tree
MetLife|MetLife Building, former Pan Am Building, Manhattan, New York City|wide octagonal office building marked MetLife behind Grand Central on Park Avenue
GrandCentral|Grand Central Terminal, Manhattan, New York City|a low ornate railway station facade with three enormous arched windows and a statue above a clock on 42nd Street
UNHQ|United Nations Secretariat Building, New York City|a thin rectangular slab of green glass with white stone ends beside flags along the East River
Flatiron|Flatiron Building, Broadway and Fifth Avenue, New York City|a narrow triangular wedge shaped limestone building with a rounded prow at a Manhattan intersection
Citigroup|Citigroup Center, 601 Lexington Avenue, New York City|a silver striped skyscraper with a steeply slanted roof on tall stilts in Midtown Manhattan
Bryant|Bank of America Tower, One Bryant Park, New York City|faceted glass skyscraper with a long offset mast and angled crown beside Bryant Park
Hearst|Hearst Tower, Manhattan, New York City|a glass skyscraper with a diagonal steel diamond grid above a historic limestone base
Liberty|Statue of Liberty, Liberty Island, New York Harbor|the green copper statue of a crowned woman holding a torch above a stone pedestal on an island
Oculus|World Trade Center Transportation Hub, Oculus, New York City|a bright white wing shaped railway station with long ribs reaching upwards at Ground Zero
Woolworth|Woolworth Building, Lower Manhattan, New York City|ornate pale Gothic skyscraper with a green copper pyramid roof and narrow pinnacles near City Hall
Wall40|40 Wall Street, Bank of Manhattan Trust Building, New York City|a stepped brown Art Deco skyscraper with a tall green pyramidal crown in the Financial District
Spruce8|8 Spruce Street, New York by Gehry, Manhattan, New York City|a tall silver apartment tower with rippled stainless steel walls near the Brooklyn Bridge
BrooklynTower|The Brooklyn Tower, 9 DeKalb Avenue, Brooklyn, New York City|a tall dark faceted black and bronze skyscraper with narrow vertical fins in Downtown Brooklyn
Williamsburgh|Williamsburgh Savings Bank Tower, One Hanson Place, Brooklyn, New York City|a historic stepped masonry skyscraper with a four sided clock and rounded dome in Brooklyn
Hudson30|Goldman Sachs Tower, 30 Hudson Street, Jersey City, New Jersey|a blue glass office skyscraper along the Hudson River on the Jersey City waterfront facing Lower Manhattan
WTC3|Three World Trade Center, Lower Manhattan|a modern glass skyscraper with exposed silver diamond braces in New York
WTC4|Four World Trade Center in New York|a smooth blue mirror tower stepping up at its parapet in lower Manhattan
WTC7|Seven World Trade Center in New York|a reflective glass tower on a metallic louvered podium in Manhattan
BrooklynBridge|Brooklyn Bridge between Manhattan and Brooklyn, New York City|a suspension bridge with massive stone towers pierced by twin pointed arches and a web of cables over the East River
Niagara|Horseshoe Falls, Niagara Falls, Canada and USA|wide horseshoe shaped cliff pouring turquoise water and white spray beside a city
Victoria|Victoria Falls on the Zambezi, Zambia and Zimbabwe|a long straight curtain of waterfalls across a deep narrow canyon in Africa
Iguazu|Iguazu Falls, Devil's Throat, Argentina and Brazil|many waterfalls around lush rainforest islands plunging into a horseshoe canyon
Angel|Angel Falls in Venezuela|a thin waterfall falling from an extremely tall flat topped tepui mountain in the jungle
Kaieteur|Kaieteur Falls in Guyana|a broad high single waterfall flowing over a sandstone ledge in a tropical forest
Huangguoshu|Huangguoshu Waterfall, Guizhou, China|wide white falls in many separate streams over a green limestone cliff in southern China
Skogafoss|Skogafoss waterfall, Iceland|a vertical rectangular waterfall between dark green mossy cliffs and a black gravel beach
Dettifoss|Dettifoss waterfall in Iceland|a powerful grey glacial waterfall plunging into a barren rocky basalt canyon
Rhine|Rhine Falls in Schaffhausen, Switzerland|broad low cascades around rocky islands and a viewing platform on the river Rhine
ArcTriomphe|Arc de Triomphe in Paris, France|huge pale stone triumphal arch with sculpted piers at a circular traffic junction
Sagrada|Sagrada Familia Basilica, Barcelona, Spain|Gaudi basilica with a forest of perforated tapering stone bell towers topped with mosaic pinnacles
Pisa|Leaning Tower of Pisa in Italy|white marble tilted cylindrical Italian bell tower with six rings of open arched galleries
Brandenburg|Brandenburg Gate, Berlin, Germany|wide neoclassical gate with six Doric columns and a bronze quadriga of four horses
Parthenon|Parthenon, Athens, Greece|ancient Doric marble temple ruins above the Acropolis
Hagia|Hagia Sophia in Istanbul, Turkey|pink stone mosque with four tall minarets around a huge grey dome and half domes
Florence|Cathedral of Santa Maria del Fiore in Florence, Italy|huge red terracotta octagonal dome with white ribs over Florence and a marble bell tower
Cologne|Cologne Cathedral, Germany|two soaring dark Gothic filigree spires on a medieval church by the Rhine
Belem|Belem Tower in Lisbon, Portugal|pale stone square fortress tower with rounded turrets on the Tagus river
StPauls|Saint Paul's Cathedral, London, England|large grey ribbed dome with a colonnade, lantern and twin bell towers
Glories|Torre Glories, formerly Torre Agbar in Barcelona, Spain|red and blue glass bullet shaped skyscraper with a rounded top
Campanile|St Mark's Campanile in Venice, Italy|red brick square bell tower with a green pyramidal roof and white belfry
ChinaZun|China Zun, CITIC Tower, Beijing, China|a tall blue glass skyscraper tapering to a waist and flaring out at its concave crowned roof
CCTV|CCTV Headquarters, Beijing, China|a dark glass loop of leaning towers connected by a giant angular cantilever and covered in diagonal steel braces
MacauTower|Macau Tower, Macau, China|a waterfront concrete tower with a ring shaped glass observation deck and tall red and white antenna
ICC|International Commerce Centre, West Kowloon, Hong Kong|a tall silver glass skyscraper with recessed corners and fins above Victoria Harbour
IndiaGate|India Gate, New Delhi, India|a monumental sandstone war memorial arch with an urn on top on Kartavya Path
LotusTemple|Lotus Temple, New Delhi, India|a white marble flower with twenty seven curved petals set in a circle of turquoise pools
Cocoon|Mode Gakuen Cocoon Tower, Shinjuku, Tokyo, Japan|an oval glass skyscraper covered in a white diagonal web tapering at the top and bottom
KLTower|Menara Kuala Lumpur, Malaysia|a concrete telecommunications tower with a patterned bulbous viewing pod and a tall red and white mast on Bukit Nanas
Monas|National Monument, Jakarta, Indonesia|a tall square white monument and a golden flame above a broad white bowl on Merdeka Square
Bitexco|Bitexco Financial Tower, Ho Chi Minh City, Vietnam|a tapering flower bud shaped glass tower with an oval helicopter landing pad sticking out of the side
Qutb|Qutb Minar, Delhi, India|a tapered red sandstone fluted minaret with narrow projecting balconies and pale marble upper levels
Heaven|Hall of Prayer for Good Harvests, Temple of Heaven, Beijing, China|a circular red temple with three tiers of blue tiled eaves above white marble steps
MeridianGate|Meridian Gate, Wumen, Forbidden City, Beijing, China|a U-shaped red palace gate with five golden roofed pavilions along the main wall and two projecting wings
ForbiddenCity|Three Great Halls, Forbidden City, Beijing, China|the Hall of Supreme Harmony and two other golden tiled throne halls on a three-tiered white marble terrace with flights of stone stairs
InnerCourt|Inner Court of the Forbidden City, Beijing, China|the Palace of Heavenly Purity and a smaller square pavilion among tightly packed yellow tiled roofs and enclosed red courtyards
PeoplesHeroes|Monument to the People's Heroes, Tiananmen Square, Beijing, China|a tall rectangular granite stele with a gold Chinese inscription and carved reliefs on a white stepped pedestal in the middle of a huge plaza
GreatHall|Great Hall of the People, Tiananmen Square, Beijing, China|a long pale stone building with a red circular emblem above twelve tall round columns and a wide granite staircase
ChinaMuseum|National Museum of China, Tiananmen Square, Beijing, China|the broad ochre museum with two long wings and a monumental square pillared gateway framing a recessed west entrance
MaoHall|Mausoleum of Mao Zedong, Tiananmen Square, Beijing, China|a low square memorial hall surrounded by pale square columns with a double golden roof and broad steps
Zhengyang|Zhengyangmen Gate Tower, Qianmen, Beijing, China|a red timber gatehouse with three rows of dark green eaves on a long grey stone wall with a single arched gateway
Qianmen|Zhengyangmen Archery Tower, Qianmen, Beijing, China|a grey brick fortress with four rows of small square arrow windows under a double tiled roof facing Qianmen Street
NCPA|National Centre for the Performing Arts, the Giant Egg, Beijing, China|a silver titanium half ellipsoid with a sweeping central glass curtain reflected in the surrounding oval pool
WaterCube|Beijing National Aquatics Center, Water Cube, Olympic Green, Beijing, China|a low rectangular Olympic swimming venue clad in translucent blue bubble cells next to the Bird's Nest stadium
DrumTower|Beijing Drum Tower, Gulou, Beijing, China|a broad vermilion drum tower with sweeping tiled roofs above three arches overlooking the hutong rooftops
BellTower|Beijing Bell Tower, Zhonglou, Beijing, China|a square grey brick bell tower with arched openings and a dark tiled roof across a courtyard from the red Drum Tower
Duanmen|Duanmen Gate, Imperial City, Beijing, China|a single gatehouse with two golden eaves on a red wall pierced by five arches between Tiananmen and the Meridian Gate
GuomaoA|China World Trade Center Tower III, Guomao Tower 3A, Beijing, China|a tall rectangular glass skyscraper with vertical silver fins and a screened flat crown in the Guomao skyline
GuomaoB|China World Trade Center Tower 3B, Hotel Jen, Guomao, Beijing, China|a rounded glass office and hotel tower with pleated sides and open roof trusses alongside its taller square neighbour
Yintai|Beijing Yintai Centre, Park Hyatt Beijing, China|three pale rectangular towers on a shared podium with a tall square rooftop lantern on the central hotel
JingGuang|Jing Guang Centre, Beijing, China|a blue glass skyscraper with a quarter circle facade and dark horizontal bands in the Beijing business district
Fortune|Beijing Fortune Financial Center, Beijing, China|a tall blue glass office tower split into two vertical blades with sloping ends at the roof
Corcovado|Christ the Redeemer on Corcovado, Rio de Janeiro, Brazil|a monumental stone statue of Christ with outstretched arms overlooking Rio from a wooded mountain
USCapitol|United States Capitol, Washington DC, USA|a broad white neoclassical building with a ribbed dome crowned by a bronze statue and two symmetrical wings
Kukulkan|El Castillo, Chichen Itza, Yucatan, Mexico|a square Mayan step pyramid with steep stone staircases up to a small temple
Costanera|Gran Torre Santiago, Santiago, Chile|a tall blue glass tower with beveled corners tapering toward the open crown against the Andes
Biosphere|Montreal Biosphere, Quebec, Canada|an open white triangular steel geodesic sphere around a museum on Saint Helen's Island
BAObelisco|Obelisco de Buenos Aires, Argentina|a white four-sided obelisk with four small windows near its pointed tip in the middle of a wide avenue
Latino|Torre Latinoamericana, Mexico City, Mexico|a stepped office tower with horizontal silver bands topped by a tall antenna above historic buildings
CairoTower|Cairo Tower, Cairo, Egypt|a slender lotus-shaped concrete lattice tower with a circular observation deck on an island in the Nile
HassanII|Hassan II Mosque, Casablanca, Morocco|a very tall square minaret decorated with turquoise geometric tiles beside a green-roofed mosque on the Atlantic
KICC|Kenyatta International Convention Centre, Nairobi, Kenya|a cylindrical terracotta skyscraper with horizontal bands, a saucer shaped top and an adjacent conical auditorium
Maqam|Martyrs' Memorial, Algiers, Algeria|three curved concrete palm fronds rising from a hilltop plaza and meeting above a central flame
Brasilia|National Congress of Brazil, Brasilia, Brazil|twin rectangular towers linked by a skybridge between a white dome and a huge upturned bowl
Kingdom|Kingdom Centre, Riyadh, Saudi Arabia|blue oval skyscraper with a vast inverted arch and a thin sky bridge across the top
Faisaliah|Al Faisaliah Centre, Riyadh, Saudi Arabia|slender tapering pyramidal skyscraper with a golden sphere inside its open apex
Kuwait|Kuwait Towers, Kuwait City|three white needle towers bearing turquoise tiled spheres beside the gulf
Bahrain|Bahrain World Trade Center, Manama, Bahrain|two pointed sail towers joined by three wind turbines
Torch|Aspire Tower, the Torch Doha, Qatar|a slender hourglass lattice tower supporting a flared torch with a slant cut crown
ElJem|Amphitheatre of El Jem, Tunisia|a huge Roman oval arena of warm sandstone with three tiers of arches in North Africa
Djenne|Great Mosque of Djenne, Mali|a massive earthen mosque with wooden beams projecting from three mud towers
Axum|Obelisk of Axum, Ethiopia|slender ancient grey stone stele carved with rows of false windows on a hillside
Khazneh|Al Khazneh in Petra, Jordan|the rose red Treasury facade carved into a canyon cliff with columns and a circular upper temple
Stonehenge|Stonehenge in Wiltshire, England|prehistoric circle of huge upright grey stones with lintels in green fields
BlueMosque|Sultan Ahmed Mosque, Istanbul, Turkey|six slender minarets around cascading grey domes in Istanbul
AngkorWat|Angkor Wat, Siem Reap, Cambodia|five carved lotus bud sanctuary towers over a rectangular terraced temple and galleries
Borobudur|Borobudur temple, Java, Indonesia|square grey stone Buddhist pyramid with circular terraces of perforated bell shaped stupas
Shwedagon|Shwedagon Pagoda, Yangon, Myanmar|a towering gilded bell shaped stupa with a pointed golden spire
Himeji|Himeji Castle, Japan|white Japanese castle with multiple black tiled sweeping roofs on a stone rampart
Dayan|Giant Wild Goose Pagoda, Xi'an, China|seven storey square tapering brick Buddhist pagoda with arched openings
Boudha|Boudhanath stupa in Kathmandu, Nepal|a round white Buddhist dome with Buddha eyes on a square golden spire and prayer flags
MachuPicchu|Machu Picchu, Peru|stepped Incan terraces and stone walls on a green mountain ridge in the Andes
Teotihuacan|Pyramid of the Sun, Teotihuacan, Mexico|massive wide Mesoamerican stepped pyramid with long central stone staircase
TikalII|Temple of the Masks at Tikal, Guatemala|three broad stepped tiers and a dark comb above a pale sanctuary in the Great Plaza
Tikal|Temple I at Tikal, Guatemala|steep jungle Mayan pyramid with a tall stone temple roof comb and central steps
Tongariki|Ahu Tongariki, Rapa Nui, Chile|a row of fifteen tall dark moai stone statues on a low coastal platform
Exhibition|Royal Exhibition Building in Melbourne, Australia|cream exhibition palace with a prominent dark dome and arched entrances in a park
Beehive|Beehive parliament building in Wellington, New Zealand|a round inverted conical office building with horizontal layers at Parliament
CapitalGate|Capital Gate, Abu Dhabi, UAE|a curving leaning blue glazed tower wrapped in diagonal steel grid
Verre|53 West 53, Tower Verre by Jean Nouvel, New York City|tall tapering dark glass tower above MoMA with irregular diagonal bronze beams and angled peaks
Vessel|Vessel in Hudson Yards, New York City|copper honeycomb of open stairs and glass balconies shaped like a widening basket
Shed|The Shed at Hudson Yards, New York City|a white rolling arts venue with a quilted inflated facade of slanted diamonds on giant wheels
NYTimes|The New York Times Building, Eighth Avenue, Manhattan|silver office tower with pale ceramic sun screens projecting past the roof and a tall central mast
WinterGarden|Winter Garden Atrium, Brookfield Place, New York City|a semicircular glass barrel vault with palm trees inside facing the marina at Battery Park City
StPatrickNY|St. Patrick's Cathedral, Fifth Avenue, Manhattan, New York|two tall white Gothic spires flanking a rose window and three pointed arch entrances in Midtown
WashingtonArch|Washington Square Arch, Greenwich Village, New York|single marble triumphal arch with two figures facing Fifth Avenue at Washington Square Park
NYLibrary|New York Public Library, Stephen A. Schwarzman Building, New York|stone lions guarding broad steps beneath three vaulted arches and paired columns beside Bryant Park
GuggenheimNY|Solomon R. Guggenheim Museum, Fifth Avenue, New York|Frank Lloyd Wright's white spiral museum widening toward the glass skylight on Museum Mile
RadioCity|Radio City Music Hall, Rockefeller Center, New York|red Radio City letters over a blue wraparound marquee below a limestone Art Deco office tower on Sixth Avenue"""
NEGATIVE="""a cat or dog
a photo of a person
a portrait, selfie or group photo
a meal with food and drinks
an indoor room
a computer interface or code
a document containing text
an empty sky with clouds
a painting or a cartoon
trees in a park
an image of a car on a road
an airplane flying in the sky
a screenshot of a rocket or airplane in Kerbal Space Program
space, stars and planets
a mountain range and an open field
a typical street scene with houses
a blank dark image
a beach and the ocean"""
def parse():
    items=[line.split('|') for line in TEXT.splitlines()]
    names=[i[0] for i in items]
    wanted={'WTCClassic','BrooklynBridge'}
    for path,cls in [
        ('Landmarks','Mark'),('NYMidtown','Mark'),('NYHarbor','Mark'),('TradePlaza','Mark'),
        ('EuropeSet','Mark'),('AsiaSet','Mark'),('AmericasSet','Mark'),('GulfSet','Mark'),
        ('AncientSet','Mark'),('OrientSet','Mark'),('PacificSet','Mark'),
        ('NYModernSet','Mark'),('NYCultureSet','Mark'),
        ('BeijingPalace','Mark'),('BeijingAxis','Mark'),('BeijingNorth','Mark'),('BeijingCBD','Mark'),
        ('Cascades','FallSite')
    ]:
        f=ROOT/'Unity'/'Assets'/'City'/(path+'.cs')
        wanted.update(re.findall(r'new '+cls+r'\("([^"]+)"',f.read_text(encoding='utf-8-sig')))
    assert len(set(names))==len(names) and set(names)==wanted,(wanted-set(names),set(names)-wanted)
    # Check against the same exported IDs that the in-game result picker uses.
    ids=['WTCClassic']
    for name in ('landmarks','waterfalls'):
        with (ROOT/'Checks'/(name+'.csv')).open(encoding='utf-8-sig',newline='') as fp:
            ids.extend(r['id'] for r in csv.DictReader(fp))
    if sorted(names)!=sorted(ids):
        raise ValueError(f'Missing IDs {set(ids)-set(names)}, unknown IDs {set(names)-set(ids)} or duplicate IDs')
    return items

def unit(x):
    return x/np.maximum(1e-8,np.linalg.norm(x,axis=-1,keepdims=True))

def build(refresh=None):
    labels=parse()
    keys={t[0] for t in labels}
    dst=MODELS/'sites.npz'
    gallery,examples=[],[]
    previous={}
    if refresh:
        # Patch a released gallery without accidentally indexing unrelated local renders.
        # A view number disambiguates multiple examples of the same site.
        with np.load(dst,allow_pickle=False) as old:
            gallery=list(old['gallery'])
            examples=old['examples'].tolist()
            previous=dict(zip(old['ids'].tolist(),old['features']))
            negatives=old['negatives']
        if set(examples)-keys or len(gallery)!=len(examples):
            raise ValueError('Existing gallery does not match the site list')
        for item in refresh:
            filename,_,view=item.partition('=')
            key=filename.split('-',1)[0]
            if key not in keys or Path(filename).name!=filename or not filename.endswith('-day.png'):
                raise ValueError(f'Expected a known daytime reference in Checks, got {filename}')
            slots=[i for i,value in enumerate(examples) if value==key]
            if not view and len(slots)>1:
                raise ValueError(f'Choose a 1-based view number for {key}')
            ordinal=int(view or '1')
            if ordinal<1 or ordinal>len(slots)+1:
                raise ValueError(f'Invalid view number for {key}')
            with Image.open(ROOT/'Checks'/filename) as im:
                vector=edges(im)
            if ordinal<=len(slots):
                gallery[slots[ordinal-1]]=vector
            else:
                examples.append(key)
                gallery.append(vector)
    tok=Tokenizer.from_file(str(WORK/'tokenizer.json'))
    if not hasattr(tok,'encode'):tok=tok.compile()
    args=ort.SessionOptions()
    args.intra_op_num_threads=4
    args.inter_op_num_threads=1
    model=ort.InferenceSession(str(WORK/'text_model_quantized.onnx'),args,providers=['CPUExecutionProvider'])
    def encode(text):
        encoded=[tok.encode(t).ids[:77] for t in text]
        mx=max(map(len,encoded))
        mat=np.array([ids+[49407]*(mx-len(ids)) for ids in encoded],np.int64)
        return unit(model.run(['text_embeds'],dict(input_ids=mat))[0])
    groups=[]
    for key,name,description in labels:
        if key in previous:
            groups.append(previous[key])
            continue
        prompts=[f'a photo of {name}',f'an aerial view of {name}',f'{name} at night',
                 f'a video game screenshot of {name}',f'a photo of {description}',f'{name}, {description}']
        groups.append(encode(prompts))
    MODELS.mkdir(parents=True,exist_ok=True)
    if not refresh:
        negatives=encode(NEGATIVE.splitlines())
        for path in sorted((ROOT/'Checks').glob('*-day.png')):
            key=path.stem.split('-',1)[0]
            if key not in keys:continue
            with Image.open(path) as im:
                gallery.append(edges(im));examples.append(key)
    temp=dst.with_suffix('.tmp.npz')
    np.savez_compressed(temp, features=np.asarray(groups), negatives=negatives,
                        gallery=np.asarray(gallery).reshape((-1,5120)),examples=np.asarray(examples),
                        ids=np.asarray([t[0] for t in labels]), names=np.asarray([t[1] for t in labels]))
    temp.replace(dst)
    if not refresh:
        for src,target in [(WORK/'vision_model_quantized.onnx',MODELS/'vision.onnx'),
                           (WORK/'clip-license.txt',DEST/'CLIP-LICENSE.txt')]:
            if not target.exists() or not filecmp.cmp(src,target,shallow=False):
                shutil.copyfile(src,target)
    print('Encoded',len(groups),'locations,',len(negatives),'distractors,',len(gallery),'examples:',dst)
if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--refresh',nargs='+',metavar='FILENAME[=N]',
                        help='Reuse existing text vectors and gallery. Encode new IDs and update only these Checks views, e.g. ESB-east-day.png=3 Opera-day.png Pentagon-day.png')
    build(parser.parse_args().refresh)
