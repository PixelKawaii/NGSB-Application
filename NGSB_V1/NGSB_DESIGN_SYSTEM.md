# NGSB Design System ("Gold & Charcoal")

Reference for reusing the NGSB website look in the Android app and future apps.
Source: `Content/Business-Design/ngsb-theme.css`, `ngsb-pages.css`, `Views/Shared/_NGSBLayout.cshtml`.
The website is built on **Materialize CSS 1.0.0** + **Material Icons**, customized with the styles below.

---

## 1. Design Concept

- **Mood:** premium, trustworthy, "banking / gold standard". Dark charcoal surfaces with gold accents on a soft light-grey canvas.
- **Principles**
  1. **Dark headers, light content**: hero, navbar, footer and table headers are charcoal; the body is light grey with white cards.
  2. **Gold = action & emphasis**: primary buttons, active states, focus rings, dividers, icons on dark.
  3. **Very rounded**: cards 18-20px, hero/footer 28px, buttons and chips fully pill-shaped (30px).
  4. **Light, airy typography**: thin/light weights (300) for titles, uppercase letter-spaced micro-labels.
  5. **Soft depth**: layered shadows, overlapping "lift" cards, glassmorphism on dark backgrounds, slow floating glow blobs.

---

## 2. Color Palette

### Brand
| Token | Hex | Usage |
|---|---|---|
| `gold` | `#FFC107` | Primary accent, borders, underline, focus line, icons |
| `gold-light` | `#FFD54F` | Text/icons on dark, active nav, labels, amounts |
| `gold-orange` | `#FF9800` | Gradient end for buttons, input label focus |
| `gold-link` | `#E09B00` | Text links on light backgrounds |
| `gold-chip-text` | `#6D4C00` | Text inside gold chips |
| `gold-tint` | `#FFF8E1` | Gold chip background |
| `gold-hover-tint` | `#FFFBEA` | Table row / social link hover background |
| `dark` | `#1A1A1A` | Navbar, buttons, darkest surface |
| `charcoal` | `#2B2B2B` | Mid stop of dark gradient |
| `bronze-dark` | `#3D3320` | Warm brown end of dark gradient |

### Neutrals
| Token | Hex | Usage |
|---|---|---|
| `bg-top` / `bg-bottom` | `#F5F5F5` → `#ECECEC` | Page background (vertical gradient) |
| `surface` | `#FFFFFF` | Cards, tables, logo plates |
| `text-heading` | `#212121` | Titles, values |
| `text-body` | `#424242` | Body text, ghost button text |
| `text-muted` | `#757575` | Notes |
| `text-subtle` | `#9E9E9E` | Labels, captions, inactive icons |
| `text-on-dark` | `#E0E0E0` / `#BDBDBD` | Nav links / descriptions on dark |
| `border` | `#BDBDBD` (ghost btn), `#EEEEEE`, `#F0F0F0` (dividers) | |

### Signature Gradients
| Name | Value | Use |
|---|---|---|
| **Dark hero** | `linear-gradient(135deg, #1A1A1A 0%, #2B2B2B 55%, #3D3320 100%)` | Hero, auth header, sidenav header, footer (footer uses 70% for mid stop) |
| **Gold button** | `linear-gradient(135deg, #FFC107, #FF9800)` | Primary button |
| **Icon badge** | `linear-gradient(135deg, #2B2B2B, #3D3320)` | Icon squares |
| **Table header** | `linear-gradient(135deg, #1A1A1A, #3D3320)` | Admin table head |
| **Page bg** | `linear-gradient(180deg, #F5F5F5, #ECECEC)` | Body |
| **Section line** | `linear-gradient(90deg, #FFC107, transparent)` | Divider next to titles |
| **Glow blob** | `radial-gradient(circle, rgba(255,193,7,.35), rgba(255,193,7,0) 70%)` | Decorative circles in hero |

### Translucent values
- Navbar: `rgba(26,26,26,.96)`; footer copyright bar: `rgba(0,0,0,.35)`
- Glass box: fill `rgba(255,255,255,.08)`, border `rgba(255,213,79,.4)`, blur 6px
- Gold outline button border: `rgba(255,213,79,.5)`; hover fill `rgba(255,193,7,.12)`

### Bank / Brand gradients (account cards, 135deg)
| Bank | From → To |
|---|---|
| Maya | `#00B464` → `#0B3D2E` |
| GCash | `#0070E0` → `#003A8C` |
| BDO | `#0033A0` → `#FFB81C` |
| Mari | `#FF6F00` → `#E64A19` |
| GoTyme | `#00C2C7` → `#232F6B` |
| CIMB | `#EC1C24` → `#7A0C10` |

---

## 3. Typography

- **Font:** Materialize default = **Roboto** (system sans fallback). Use Roboto on Android (default).
- **Icons:** Material Icons.

| Role | Size | Weight | Notes |
|---|---|---|---|
| Hero title | h-large | 300 (Light) | letter-spacing 1px, white |
| Section title (h4/h5) | h4/h5 | 300 | `#212121` |
| Card title | h5 | 400 | `#212121` |
| Hero subtitle / eyebrow | .85rem (~14sp) | 400 | UPPERCASE, spacing 3px, `gold-light` |
| Hero description | 1.1rem (~18sp) | 400 | `#BDBDBD`, max width 640 |
| Big amount | 2.4rem (~38sp) | 600 | `gold-light` on dark |
| Balance (cards) | 1.8rem (~29sp) | 600 | `#212121` |
| Micro label | .78-.85rem (~12-14sp) | 400 | UPPERCASE, spacing 2px, `#9E9E9E` |
| Quote | 1.25rem (~20sp) | italic | `#424242` |
| Account number | – | – | Monospace (Courier New), spacing 3px |
| Table header | .8rem | 500 | UPPERCASE, spacing 1px, `gold-light` |
| Dark chip | .75rem | – | UPPERCASE, spacing 2px |
| Nav links | – | 400 | spacing .5px |

(1rem = 16px ≈ 16sp.)

---

## 4. Shape, Spacing & Elevation

**Corner radius**
| Element | Radius |
|---|---|
| Hero / auth header bottom, footer top | 28dp (only the outer two corners) |
| Cards (`ngsb-card`, `auth-card`, bank card) | 20dp |
| Lift card, glass box, tip card | 18dp |
| Admin table | 16dp |
| Social link, logo plate | 16dp |
| Icon badge (52dp), bank logo | 14dp |
| Small logo plates | 10-12dp |
| Buttons, chips, outline pills | 30dp (pill) |

**Spacing**: card padding 24dp (auth: 30/28), hero padding 40 top / 70 bottom, grid gaps 10-14dp, section title margin 30 top / 14 bottom. Navbar height 70dp.

**Elevation / shadows**
- Navbar: `0 2 14 rgba(0,0,0,.25)`
- Icon badge: `0 4 10 rgba(0,0,0,.2)`
- Logo plate on dark: `0 6 20 rgba(0,0,0,.35)`
- Card hover: `0 16 30 rgba(0,0,0,.18)` + translateY -6dp (bank card -8dp)
- Gold button hover glow: `0 8 18 rgba(255,152,0,.4)`

---

## 5. Components

### Navbar / App Bar
- Height 70dp, bg `rgba(26,26,26,.96)`, shadow.
- Logo on a **white rounded plate** (radius 12, padding 4×10, height 46).
- Links `#E0E0E0`; hover/active → `gold-light` with a **2dp gold underline** that scales in from center (0→1, 250ms).
- Logout: pill with 1dp `rgba(255,213,79,.5)` border, icon + text, hover fill gold 12%.
- Mobile: hamburger → sidenav. Sidenav header uses the dark gradient, white logo plate, brand name in gold-light, UPPERCASE, spacing 2px, .8rem. Menu icons `#9E9E9E`.
- **Android equivalent:** TopAppBar/Navigation Drawer with those colors; active tab gets gold indicator.

### Hero Header
- Dark gradient, white text, bottom corners 28dp, padding 40/70.
- Two decorative **glow blobs** (320dp top-right offset -120/-60; 220dp bottom-left offset -90/-40) that float vertically 25dp over 8s ease-in-out infinite (second delayed 4s).
- Eyebrow (gold-light, uppercase), light title, grey description.
- **Glass box** for key figure (e.g. total balance): label + big gold amount.

### Lift Card
White card overlapping the hero (`margin-top: -45dp`, z above), radius 18, **6dp gold left border**. Used for quotes/highlights.

### Standard Card (`ngsb-card`)
White, radius 20, padding 24, fade-up entrance (opacity 0→1, translateY 25→0, 600ms). Hover-lift variant on desktop. Header row: **icon badge** + title (gap 14).

### Auth Card (login/register)
Dark gradient top (52% height, bottom radius 28) with glow blobs; centered logo plate (64dp tall, radius 16) and eyebrow; white card radius 20 with **6dp gold TOP border**, light 300-weight title; full-width 44dp buttons.

### Section Title
Light-weight heading + flexible 2dp gold→transparent line to the right.

### Buttons
| Type | Style |
|---|---|
| **Gold (primary)** | Gradient `#FFC107→#FF9800`, text `#1A1A1A`, weight 600, pill, letter-spacing .5, hover glow |
| **Dark** | `#1A1A1A` bg, white text, pill; hover `#333333` |
| **Ghost (secondary)** | Transparent, text `#424242`, 1dp `#BDBDBD` border, pill, hover `#F5F5F5` |
| Small (tables) | Pill, margin 2 |

### Chips
- **Gold chip:** bg `#FFF8E1`, text `#6D4C00`, border 1dp `rgba(255,193,7,.5)`, pill, padding 4×14, .9rem.
- **Dark chip:** bg `#1A1A1A`, text `gold-light`, pill, uppercase, spacing 2px, .75rem.

### Icon Badge
52×52dp, radius 14, gradient `#2B2B2B→#3D3320`, icon `gold-light`, shadow.

### Form Inputs (Materialize underline style)
- Default underline; on focus underline + 1dp glow become **gold `#FFC107`**; floating label and prefix icon turn **`#FF9800`**.
- Android: Material TextField (outlined or filled) with `primary = #FFC107`, focused label `#FF9800`.
- Links: `#E09B00`, weight 500, underline on hover.

### Bank Account Card
- Radius 20, overflow hidden. **Top (min 150dp):** bank gradient, white text, decorative translucent white circle (160dp, `rgba(255,255,255,.12)`, offset -50/-50) at top-right; **logo tile** 52dp radius 14 white; bank name 1.4rem/500; account number monospace spacing 3px.
- **Body (white, padding 18/20):** uppercase balance label, big balance 1.8rem/600, note row with gold 18dp info icon (`#757575` text), full-width pill button.
- Hover: lift -8dp.

### Tip Card
Radius 18, centered, padding 24/16, icon 2.6rem; hover scale 1.04.

### Admin Table
White, radius 16, clipped. Header dark gradient `#1A1A1A→#3D3320` with gold-light uppercase text. Row hover `#FFFBEA`. Pill action buttons.

### Contact / Social
- Row: icon + (label uppercase `#9E9E9E`, value `#212121` 1.05rem), bottom divider `#F0F0F0`.
- Social link: 1dp `#EEE` border, radius 16, padding 14×16, 42dp logo (radius 10), URL grey; hover → gold border, `#FFFBEA` bg, shift right 4dp; trailing gold arrow.

### Footer
Dark gradient (`#1A1A1A→#2B2B2B 70%→#3D3320`), top radius 28, margin-top 50. Eyebrow in gold-light uppercase (.75rem, spacing 3px), light 300 headings, links `#BDBDBD` → gold-light hover, copyright bar `rgba(0,0,0,.35)` with 1dp `rgba(255,213,79,.15)` top border.

---

## 6. Motion

| Animation | Spec |
|---|---|
| `floaty` | translateY 0 → 25 → 0, 8s ease-in-out infinite (glow blobs) |
| `fadeUp` | opacity 0→1 & translateY 25→0, 600ms, ease, on cards |
| Hover transitions | color .25s, card transform/shadow .3s, link `.2-.25s` |
| Nav underline | scaleX 0→1, 250ms |
| Quote fade | opacity .5s |

---

## 7. Android Implementation

### `res/values/colors.xml`
```xml
<resources>
    <color name="ngsb_gold">#FFC107</color>
    <color name="ngsb_gold_light">#FFD54F</color>
    <color name="ngsb_gold_orange">#FF9800</color>
    <color name="ngsb_gold_link">#E09B00</color>
    <color name="ngsb_gold_chip_text">#6D4C00</color>
    <color name="ngsb_gold_tint">#FFF8E1</color>
    <color name="ngsb_gold_hover">#FFFBEA</color>

    <color name="ngsb_dark">#1A1A1A</color>
    <color name="ngsb_charcoal">#2B2B2B</color>
    <color name="ngsb_bronze">#3D3320</color>

    <color name="ngsb_bg_top">#F5F5F5</color>
    <color name="ngsb_bg_bottom">#ECECEC</color>
    <color name="ngsb_surface">#FFFFFF</color>
    <color name="ngsb_text_heading">#212121</color>
    <color name="ngsb_text_body">#424242</color>
    <color name="ngsb_text_muted">#757575</color>
    <color name="ngsb_text_subtle">#9E9E9E</color>
    <color name="ngsb_text_on_dark">#BDBDBD</color>
    <color name="ngsb_divider">#EEEEEE</color>
</resources>
```

### Gradient drawable `res/drawable/bg_hero.xml`
```xml
<shape xmlns:android="http://schemas.android.com/apk/res/android">
    <gradient android:angle="315" android:startColor="#1A1A1A"
              android:centerColor="#2B2B2B" android:endColor="#3D3320"/>
    <corners android:bottomLeftRadius="28dp" android:bottomRightRadius="28dp"/>
</shape>
```
(Android angle 315 ≈ CSS 135deg: top-left → bottom-right.)

### Gold button `res/drawable/bg_btn_gold.xml`
```xml
<shape xmlns:android="http://schemas.android.com/apk/res/android">
    <gradient android:angle="315" android:startColor="#FFC107" android:endColor="#FF9800"/>
    <corners android:radius="30dp"/>
</shape>
```

### Material 3 theme (Compose)
```kotlin
val NgsbColors = lightColorScheme(
    primary = Color(0xFFFFC107),
    onPrimary = Color(0xFF1A1A1A),
    secondary = Color(0xFF2B2B2B),
    onSecondary = Color(0xFFFFD54F),
    tertiary = Color(0xFFFF9800),
    background = Color(0xFFF5F5F5),
    onBackground = Color(0xFF424242),
    surface = Color(0xFFFFFFFF),
    onSurface = Color(0xFF212121),
    outline = Color(0xFFBDBDBD)
)
val NgsbShapes = Shapes(
    small = RoundedCornerShape(14.dp),
    medium = RoundedCornerShape(18.dp),
    large = RoundedCornerShape(20.dp),
    extraLarge = RoundedCornerShape(28.dp)
)
val HeroBrush = Brush.linearGradient(
    listOf(Color(0xFF1A1A1A), Color(0xFF2B2B2B), Color(0xFF3D3320))
)
```
Buttons use `RoundedCornerShape(50)`; the gold gradient via `Brush.linearGradient(listOf(Color(0xFFFFC107), Color(0xFFFF9800)))`.

### XML (Material Components) theme sketch
```xml
<style name="Theme.NGSB" parent="Theme.Material3.Light.NoActionBar">
    <item name="colorPrimary">@color/ngsb_gold</item>
    <item name="colorOnPrimary">@color/ngsb_dark</item>
    <item name="colorSecondary">@color/ngsb_charcoal</item>
    <item name="colorTertiary">@color/ngsb_gold_orange</item>
    <item name="android:colorBackground">@color/ngsb_bg_top</item>
    <item name="colorSurface">@color/ngsb_surface</item>
    <item name="android:statusBarColor">@color/ngsb_dark</item>
</style>
```

---

## 8. Do & Don't

**Do**
- Keep dark gradient + gold for headers; white cards on light grey.
- Use pills for all buttons/chips; generous radius everywhere.
- Use uppercase, letter-spaced micro-labels for categories/eyebrows.
- Use gold-light (not gold) for text on dark; `#E09B00` for gold text on light (contrast).
- Put dark text (`#1A1A1A`) on gold buttons.

**Don't**
- Don't put white text on pure gold.
- Don't use sharp corners or heavy bold titles (use 300/400).
- Don't mix more than the gold accent with the bank brand gradients (those only on bank cards).
- Don't use gold for large body text areas.

---

## 9. Quick Reference

```
Brand:     Gold #FFC107 | Gold-light #FFD54F | Orange #FF9800
Dark:      #1A1A1A → #2B2B2B → #3D3320 (135deg)
Canvas:    #F5F5F5 → #ECECEC     Surface: #FFFFFF
Text:      #212121 / #424242 / #757575 / #9E9E9E
Radius:    cards 20 | hero 28 | pills 30 | badges 14
Font:      Roboto, light (300) titles, uppercase spaced labels
Icons:     Material Icons
```

