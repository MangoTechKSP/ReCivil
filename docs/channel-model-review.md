# London and Paris survey models

The [survey table](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.27/Checks/buildings.csv) contains 24 London and 24 Paris entries. Eleven buildings now use eight purpose-built forms in [ChannelReview.cs](https://github.com/MangoTechKSP/ReCivil/blob/v1.4.0-beta.27/Unity/Assets/City/ChannelReview.cs). The other 37 continue to use the survey builder. The review prioritised skyline shape, load-bearing elements and distinctive cladding visible from an aircraft.

The source coordinates, ground rings, placement tests, height fields and OSM attribution are unchanged. The ground surfaces use the existing triangulation, including concave returns. Architectural descriptions inform the upper volumes. Wing orientation, setbacks, colours and individual window positions are modelling estimates. These models do not establish new survey measurements.

## London

| Survey model | Change and evidence |
| --- | --- |
| Heron Tower · 96937598 | The 230.1 m mapped height previously read as occupied volume almost to the top. A separate mast rises above stepped terraces. Cross-bracing frames the grouped atria on the north. A projecting lift spine and two regular side frames complete the envelope. [KPF](https://www.kpf.com/project/heron-tower) describes the lift core. [Arup’s as-built section, pp. 85–88](https://www.arup.com/globalassets/downloads/arup-journal/the-arup-journal-2012-issue-2.pdf#page=85) gives a 202 m roof and 230 m mast tip. [The Skyscraper Center](https://www.skyscrapercenter.com/building/110-bishopgate/966) identifies the south-west mast position, stepped terraces and the six-storey atrium. |
| Tower 42 · 166431059 | Three folded office wings spring from a central core on separate inclined supports and finish at staggered heights. [Tower 42](https://www.tower42.com/) identifies the three leaves. [Pell Frischmann](https://pellfrischmann.com/natwest-tower-engineering/) gives 42, 38 and 34 storeys on the respective cantilevers. The split of the differences above and below the office floors is approximate. |
| One Blackfriars · 389881291 | The tower narrows at street level, swells into an asymmetric shoulder and closes with a sloping rim. Glazing changes from warm grey to silver blue. [SimpsonHaugh](https://www.simpsonhaugh.com/projects/one-blackfriars) describes the curved double envelope and graduated inner panels. [WSP](https://www.wsp.com/en-us/projects/one-blackfriars) documents the narrow base. The model retains 163 m from the survey, compared with the architect's 170 m. |
| Cromwell and Lauderdale · 34038684, 34038685 | The two distinct triangular plans retain their own rotations and returns. Each now has projecting concrete balcony fronts with upswept ends, inset penthouses and roof decks. [Historic England](https://historicengland.org.uk/listing/the-list/list-entry/1001668) identifies the triangular towers, and the [City of London committee papers, p. 69](https://democracy.cityoflondon.gov.uk/documents/b86331/Information%20Pack%2016th-Feb-2026%2013.45%20Barbican%20Residential%20Committee.pdf?T=9#page=69) describe the concrete and wind protection. |
| 70 St Mary Axe · 556686921 | A continuous semi-elliptical envelope and aluminium fins curve up from one side, over the roof and down the other. The flat ends remain glazed. [Façade contractor Focchi](https://www.focchi.it/ww/projects/70-st-mary-axe) describes the gables, fins and plant screen. [City of London](https://www.cityoflondon.gov.uk/things-to-do/architecture/modern-architecture/70-st-mary-axe) confirms the solar shading. |

## Paris and La Défense

| Survey model | Change and evidence |
| --- | --- |
| Tour First · 82466977 | The broad mapped base supports three wings. Courbevoie rises into a sloping screen, Puteaux steps down seven levels and Neuilly three. [KPF](https://www.kpf.com/project/tour-first) describes the retrofit. [Bouygues' project dossier](https://www.bouygues-construction.com/sites/default/files/dp_tour_first_05.05.11_fr.pdf) identifies the three wings and the changes to each. The highest point follows the mapped 225 m. |
| D2 · 82467015 | The ovoid ring is sampled at equal distances so that the steel diagonals meet every three floors and form six-floor diamonds. An open lattice rises above a recessed garden. [Paris La Défense](https://www.parisladefense.com/en/district/towers-buildings/d2) gives the 175 m height and structural role of the mesh. [The construction dossier](https://www.construction21.org/france/data/sources/users/12/150527dpd2frv2web.pdf) explains the diamond module, and [Béchu et Associés](https://www.bechuetassocies.com/fr/projet/tour-d2) describes the roof garden. |
| Tours Nuages 1, 2 and 3 · 67865771, 67865482, 67865438 | Each lobed plan has a continuous cloud-colour pattern and irregular window placement. The near mesh uses circular, rounded-square and drop-shaped openings. The distant mesh simplifies these to dark panes. The [French Ministry of Culture inventory](https://pop.culture.gouv.fr/notice/merimee/ACR0000682) records the mosaic treatment, window forms and varied heights. |

## CPU geometry checks

An isolated .NET Framework 4.7.2 build exercised the survey records and production geometry helpers. The near and distant meshes of all eleven buildings had finite positions, unit normals and no zero-area triangles. The largest absolute difference between a mesh's highest vertex and its survey height was 0.40 m, including projecting trim. Each distant mesh had fewer triangles than its near counterpart. CPU projections were inspected for silhouette and roof transitions. No game, Unity editor or GPU validation was performed.

| Building | Near triangles | Distant triangles | Survey height in m |
| --- | ---: | ---: | ---: |
| Heron Tower | 8,656 | 1,716 | 230.1 |
| Tower 42 | 3,995 | 1,781 | 183 |
| One Blackfriars | 13,154 | 758 | 163 |
| Cromwell Tower | 4,375 | 1,367 | 123 |
| Lauderdale Tower | 4,375 | 1,367 | 123 |
| 70 St Mary Axe | 12,160 | 2,176 | 90.5 |
| Tour First | 3,983 | 1,895 | 225 |
| D2 | 11,339 | 4,331 | 175 |
| Tour Nuages 1 | 10,930 | 3,868 | 100 |
| Tour Nuages 2 | 10,410 | 3,694 | 105 |
| Tour Nuages 3 | 5,470 | 2,070 | 50 |
