# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this
project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

The repository builds as `2.0.1-dev.N`, where `N` is the number of commits since the last tag.

### Added

- **`RibbonGroup.IsAlignedToEnd`.** Groups with `IsAlignedToEnd=true` are placed together at the tab end in
  declaration order. Groups with `IsAlignedToEnd=false` are placed from the tab start in declaration order. Any
  unused horizontal space separates the two sets of groups. See [Aligning a group to the end](docs/layout.md).

## [2.0.0] - 2026-11-02

A major version for one reason: `RibbonStrings` is gone, and the sentences it held are resource keys.
An application that never translated the ribbon builds against 2.0.0 unchanged. One that did moves its
eight assignments to the keys, through the loop under `Ribbon.TextResourceKeys`.

### Changed

- **The sentences the ribbon says on its own account are resource keys.** All eight of them —
  `RibbonGroupLauncherNameFormat`, `RibbonCollapsedGroupNameFormat`, `RibbonContextualTabNameFormat`,
  `RibbonContextualTabInGroupNameFormat`, `RibbonMinimizeRibbonName`, `RibbonExpandRibbonName`,
  `RibbonSimplifyRibbonName` and `RibbonFullRibbonName` — are declared in
  `Themes/RibbonResources.xaml` with their English as the default, beside the brushes and the
  metrics. Translating the ribbon is now the same act as recolouring it: redeclare a key in the
  application's resources, in XAML or from code. One mechanism for everything this library lets an
  application change, and nothing to remember to call before the first ribbon exists.

  Each is read where it is said rather than held from the moment a control was built, so a key
  declared into a ribbon that is already on screen is heard the next time that ribbon says anything —
  the chevron when it turns over, a group when it folds, a contextual tab whenever a screen reader
  asks. What an application declares wins over the library's default whether it was declared before
  the first ribbon was built or long afterwards; `STRINGS` in the harness measures both orderings.

- What a contextual tab announces itself as is composed by its automation peer rather than written
  into `AutomationProperties.Name` when the strip is built. A tab that comes and goes exists from the
  moment the ribbon builds its strip, which is usually long before it is ever on it, and a sentence
  written in at that moment is a sentence from before the application had said anything.

### Removed

- **`RibbonStrings`.** Eight settable static properties, replaced by the eight keys above. A static
  is one variable for a whole process, so a host with two plug-ins using this library had one set of
  sentences between them and whichever wrote last won; a resource entry belongs to an application.
  The reason the class gave for being static — that the text is built where there is no control to
  ask — does not hold: a resource lookup needs no control, and `Application.Current.Resources` is
  reachable from exactly that kind of code.

  There is no shim. Writing into the dictionary from a property would leave two ways to do one thing,
  which is what this change is for.

### Added

- `Ribbon.ContextualHeadingVisibility`, `Visible` by default. `Collapsed` draws no coloured heading over
  a set of contextual tabs and holds no row for one, so the tab names sit at the top of the strip - on
  the same line as whatever a window puts beside them in its title bar - with a contextual tab on or
  off. The tint and the accent line still mark a contextual tab in its group's colour, the group's
  name becomes the tab's tooltip, and what a screen reader is told does not change. `TabStripBounds`
  and its event follow the strip's new height.
- `Ribbon.TextResourceKeys`, the eight keys in the order the guide lists them. This is the answer to
  the one respect in which a key is worse than a property: a mistyped property does not compile,
  while a mistyped key is an entry nobody reads and a sentence that quietly goes on being said in
  English — which, for eight sentences of which three are only ever heard by a screen reader and the
  rest are a tooltip, is a
  regression nobody notices for a long time. An application that drives its translations from this
  list rather than typing the eight names out again turns a key renamed here into an exception at
  startup. One read-only member in place of eight settable ones.
- `Ribbon.TabStripBounds` and `Ribbon.TabStripBoundsChanged`: the rectangle the tab names take, in
  effective pixels and in the ribbon's own coordinates, and an event raised whenever it moves and
  whenever the display scale changes. The rectangle is as wide as the tabs need, not as wide as the
  panel they sit in - that panel is stretched across the ribbon, so its size says nothing about the
  tabs and its `SizeChanged` is silent when a contextual tab arrives. In a window too narrow for the
  tabs it still says what they need, which is the number to set a minimum window width from.
- `RibbonSplitButton`: a command with a menu of related commands beside it. It derives from WinUI's
  `SplitButton`, as the other items derive from the control that already behaves right, so `Command`,
  `Click`, `Flyout` and the automation peer - `Invoke` for the command, `ExpandCollapse` for the menu -
  are WinUI's. It takes a label, an icon and the three shapes like every other item, and its menu is a
  `FlyoutBase`, as on `RibbonDropDownButton`: a `MenuFlyout` of `MenuFlyoutItem`s, each with its own
  text, icon and command. Drawn Large, the icon is the command and the name with the chevron under it
  opens the menu; drawn Normal or Small, the chevron at the end does. Enter and Space run the command,
  Down and Alt+Down open the menu, and Esc closes it with the focus back on the button. The command's
  `CanExecute` greys out the command half alone - and, unlike WinUI's own `SplitButton`, Enter then
  does nothing rather than raising `Click` - while `IsEnabled` greys out both halves. Clicking the
  command half closes a tab opened over the content, as any other command does.

### Fixed

- Esc on the strip of tab names threw "Catastrophic failure" whenever the focus had nowhere to go
  back to - a tab reached with a click, or a page that had been unloaded since. The fallback moved
  the focus on with the overload of `FocusManager.TryMoveFocus` that takes no options, which WinUI
  refuses in a desktop app; it now passes the window's content as the search root.

## [1.0.0] - 2026-08-22

First release. The API is stable: it took its final shape while the library was being built against a
real application - a point-cloud editor whose whole ribbon runs on it - and the private
`0.1.0-dev.*` packages were where it changed. Three of the entries below say what a dev build got
wrong and what it cost to find out; they are here because that is where the shape came from.

### Added

#### The control

- The control: `Ribbon`, `RibbonTab`, `RibbonGroup`, `RibbonButton`, `RibbonToggleButton`,
  `RibbonDropDownButton`, `RibbonContentItem` and `RibbonSeparator`, with `IRibbonItem` as what the
  item types share. Each derives from the WinUI control that already behaves correctly — a
  `Button`, a `ToggleButton`, a `DropDownButton` — so `InvokePattern`, `TogglePattern`, commands and
  keyboard activation are WinUI's rather than this library's. A group takes any `UIElement` at all,
  so a `NumberBox` needs no wrapper and keeps its focus.
- `Ribbon.AllowedSizes`, attached, for declaring which shapes an item accepts, and `Ribbon.GetSize`
  for reading the one it was given.
- `RibbonItemSize` and `RibbonItemSizes`: the three shapes an item can take, and the set of them an
  item declares it accepts.
- `RibbonGroup.HasLauncher`, `LauncherFlyout` and `LauncherClick`: the small button beside a group's
  name that opens whatever the group has no room for. Off out of the box, and it goes with the name
  when the group folds - a folded group draws its button and nothing else.

#### Layout

- The layout that decides between those shapes, ahead of the control that will use it. Items step
  down through the shapes they accept before any group gives up; the group with the lowest priority
  gives way first and ties are broken from the right; a group that no longer fits folds into a
  button instead of leaving the strip; and the last resort is those buttons dropping their labels,
  one at a time and in the same order. The arrangements are generated without reference to the width
  available, which only chooses which of them to stop at, and that is what keeps the result stable,
  reversible and free of flicker.
- A row is as tall as the tallest item that sits in one - a standard control, or one with a name
  beside it - and anything taller spans as many rows as it needs of the three a group has, with
  those rows tall enough between them to hold it. A `ToggleSwitch` is therefore two rows rather than
  a tab of forty-pixel rows, and a stack of three labelled controls handed over as a single element
  is a column three rows deep: the ribbon is the height of the stack, once, not three times, and not
  two thirds of it with the first and last control cut off.
- One height for the whole ribbon: the tab that needs the most decides it and every tab is laid out
  at it, whatever width the window is. A ribbon is a strip with the whole window under it, and one
  that is taller for the tab holding a stack of controls than for the tab holding buttons moves
  everything below it each time a tab is chosen. The tabs that are not showing are asked what they
  need rather than measured, because a collapsed element measures as nothing however directly it is
  asked.
- A ribbon built from code opens at the height it keeps. The height of the strip is the tallest
  tab's, the tabs nobody has opened included, and what a tab needs is arithmetic over the natural
  heights of the items in it - which can only be read while the tab can be measured at all. A
  collapsed tab is skipped by the layout system entirely and every control under it that has never
  been given a template answers with a fraction of itself: a stack of three labelled boxes that is a
  hundred and two pixels tall measures sixty-one, and the ribbon was then built to whatever that
  fraction happened to be. A tab declared in XAML is measured long before anything is collapsed and
  never showed it; a tab built from code arrives into a ribbon that is already in the tree and is put
  away in the same turn, which is where this was found. Every tab is now measured while it can be -
  on its way out, and again whenever a group is added to it while it is away, because an application
  that generates its ribbon from its own command registry adds tabs and then fills them.
- The strip comes back down when it no longer needs the height it has. It is levelled at the top of a
  measure pass, out of what the groups knew before that pass measured them, so a height that has just
  stopped being needed is one nothing in that pass will argue with - and the ribbon stands at it
  until something else causes another pass, which in practice means until the user changes tab. The
  end of the pass now asks again, and runs the pass once more when the answer has moved.
- A group is never narrower than its own name, as in Office, so the name under a group stays
  readable however hard the ribbon is squeezed.
- A group applies its template before the layout reads anything off it, so that the first pass is as
  good as any later one. A control WinUI has never measured has no template - no name to put a floor
  under its group's width, and no parts to fold with - and a window that opens at the width it stays
  at gets that pass and no other: the strip was laid out on the understanding that a group had
  folded while the group drew itself open, and the difference went off the right-hand edge with a
  command on it.

#### Tabs, and how much of the ribbon is drawn

- `Ribbon.DisplayMode` and `RibbonDisplayMode`: `Full`, three rows to a group as in Office, and
  `Simplified`, the whole strip in one row with the group names off and every item beside its label
  or down to its icon. It is the same walk through the same states with one row instead of three and
  the tallest shape never offered, so what does not fit folds into the group's button as it always
  did rather than into a second overflow mechanism. A group holding something that cannot be drawn
  in one row - a stack of labelled controls, or an item accepting no shape below `Large` - is its
  button at every width, and is laid out inside the flyout the way a full ribbon would lay it out.
  Independent of `IsMinimized`, and nothing is rebuilt on the way: the control an application put in
  a group is the same object in both modes.
- `Ribbon.CollapseBehavior` and `RibbonCollapseBehavior`: what the chevron, a double-click on a tab
  and `Ctrl+F1` do. One gesture with one meaning, chosen by the application - `Simplify`, the
  default, drops the ribbon to one row and brings it back; `Minimize` is the Office behaviour of
  putting it away; `None` takes the chevron off and leaves the ribbon where it is. Simplifying is
  the default because a chevron in a corner is easy to press by accident, and pressing one should
  not leave somebody in front of a window with no commands in it.
- `Ribbon.IsMinimized`, with a chevron in the tab strip, a double-click on a tab and `Ctrl+F1`.
  Minimised, the ribbon leaves only its tabs and gives the room back to the window; clicking a tab
  then opens it *over* the content, transiently, without changing the property — so an application
  saving `IsMinimized` records what the user asked for rather than what they last looked at.
- `Ribbon.TabTransition`: the change from one tab to the next is drawn rather than cut. The tab
  arriving fades in from the side the user moved towards, over 160 ms, because a tab is a whole strip
  of commands replaced at once and replacing it between two frames leaves the eye to work out on its
  own that everything under the strip is now something else. It is chrome over a change that has
  already happened - the tab is chosen, laid out and hit-testable before the first frame of it is
  drawn - and what moves is a render transform and an opacity, neither of which the layout system can
  see, so the ribbon is exactly as tall throughout as it was before and nothing is measured twice.
  `Fade` drops the movement, `None` draws nothing; a system told to show no animations is obeyed
  whatever the property says, and a minimised ribbon opening a tab over the content cuts, because the
  popup that carries it arrives with an animation of its own. A change of tab landing on top of one
  still being drawn stops it, so no tab is ever left standing where a transition pushed it.
- Renaming a tab renames its header. `RibbonTab.Label` was read once, when the strip was built, so a
  tab renamed after that kept the name it was born with - which nothing had noticed because nothing
  renamed a tab. Contextual tabs needed the same path for `IsContextual`, and the label came with it.

#### Contextual tabs

- `RibbonTab.IsContextual`, `IsActive` and `SelectsWhenActivated`: a tab that is on the strip only
  while it is worth having, which is Office's contextual tab. Declared once with its groups and
  driven from then on by one ordinary two-way property, because the alternative it replaces - a fixed
  tab whose commands are switched off most of the time - never says *when* they will work, and a
  greyed-out button certainly never says that the moment has just arrived. It appears where it was
  declared rather than being moved to the end, so the visual order and `Tabs` stay the same thing; it
  steps forward as it arrives unless told not to; and when it goes it puts the user back on the tab
  they came from, or on the first tab there is when that one has gone too. It never changes the
  ribbon's height - every tab pays into the single height, the ones switched off included, because a
  ribbon that grew as a tab arrived would push the window down at the moment somebody was reaching
  into it - and nothing is rebuilt on the way, so a tab that comes and goes twenty times a minute
  costs one build. A simplified ribbon lays it out in one row like any other tab; a minimised ribbon
  shows its header without opening itself over the content, because a user who put the ribbon away
  asked for the content.
- `Ribbon.TabActivated` and `Ribbon.TabDeactivated`, raised after the strip has been rebuilt and
  after any move to the new tab, so a handler asking what is showing is told where the ribbon ended
  up rather than where it was on the way.
- `RibbonContextualGroup` and `RibbonTab.ContextualGroup`: the coloured heading over a set of
  contextual tabs, which is Office's Table Tools and Picture Tools. A group carries a name and a
  brush; point any number of contextual tabs at one instance and they are drawn under one band, and
  point a single tab at it and the band is over that tab alone. It is the answer to a question the
  two pixel accent line cannot answer - a line says *this tab is contextual* to somebody who happens
  to be looking at the strip in the second it appears, and says nothing about which tabs belong
  together or why they are here. One brush does the whole heading: the band behind the name, the tint
  behind the tabs of the group, and the line along the top of each of them, the first two drawn from
  it at `RibbonContextualTintOpacity`. The tint is the part that earns its keep - it is what makes a
  contextual tab tell itself apart from a fixed one at a glance, at any moment rather than only as it
  arrives.
- It costs the strip no height. The room for the band is held from the moment any tab is given a
  group, whether or not that tab is switched on, so a tab arriving fills room that was already there:
  `IsActive` is what changes many times a minute, and a strip that grew as a tab arrived would push
  the window down at the moment somebody was reaching into it. A ribbon with no contextual group at
  all holds no room and is exactly as tall as it was before there were bands to draw. The height of
  the band is not a theme key either: the strip holds as much room as `RibbonContextualHeading` asks
  for, so restyling the band moves the strip with it.
- The band is drawn from the left edge of the first tab of its group to the right edge of the last,
  and shrinks onto what is left as the tabs of the group are switched off one at a time.
- The tabs of a group are never narrower, between them, than the name on their band: when the name
  does not fit they are widened until it does, equally, so that two tabs of a pair stay the size of
  each other. Reported from the first application to use the heading, which has a single contextual
  tab seventy pixels wide: a band drawn only as wide as that has room for about eight characters, so
  the only thing it could say was what the tab already said - the whole of what it was added to
  carry. The other way out would have been to let the band be wider than its own tabs, which is a
  band starting or ending over somebody else's name. Widening costs the strip nothing but its own
  width, because the tab strip is a row that nothing competes for width in.

#### The keyboard

- The keyboard. The whole ribbon is one stop on the way through the window - `Tab` reaches it at the
  header of the tab on show, whichever way round it was going, and the next `Tab` leaves it - and
  everything inside it is reached with the arrow keys, which is the shape of every WinUI control that
  holds a strip of anything. Left and right move along the tabs and change the ribbon as they go,
  wrapping round the ends and stepping over contextual tabs that are switched off; `Home` and `End`
  go to either end of the strip; down goes into the commands, opening the tab over the content first
  when the ribbon is minimised; and the arrows between commands are XY focus navigation, which reads
  the geometry the layout has just settled on rather than a list this control would have to keep in
  step - so an item that has stepped down to its icon, a group that has folded into a button and a
  hosted control two rows tall are all just rectangles, and the nearest one that way is the answer.
  `Esc` comes back out: to the strip from a command, and out of the ribbon from the strip, back to
  whatever the focus came in from. It is also the only way out of a hosted control, because a
  `NumberBox` takes the arrow keys for its caret and its value and is right to - which makes it a
  trap no arrow key can leave. Office walks every command with `Tab` instead, and can, because you
  enter an Office ribbon deliberately with `F6` or `Alt`; a control that has to sit in somebody
  else's window cannot assume either, and forty tab stops between the address bar and the page is a
  ribbon nobody tabs past twice.
- The focus, drawn. These templates are the library's own, and a template that does not ask for the
  system focus visual does not get one: every place an arrow key puts somebody was moving a focus
  nobody could see, which is not navigation but guessing.
- A tab that a minimised ribbon opened over the content puts the focus back on the strip as it
  closes, rather than letting it fall wherever the window keeps its first button. The popup carrying
  the tab drops the focus on its way out and there is nothing to put back afterwards - by the time it
  says it has closed, the focus is already nowhere - so every way this control closes that tab now
  moves the focus out of it first.

#### Automation

- `RibbonAutomationPeer`: the ribbon answers to `Tab` with `SelectionPattern`, and a tab header's
  `SelectionContainer` now names it instead of being null. The headers have called themselves tab
  items since the probe found them answering to no pattern at all; a tab item with no set above it
  was half an answer, and it stopped being enough when the set of tabs became something that changes
  while the application runs. A tab that is off the strip has a collapsed header and is therefore out
  of the automation tree altogether - unfindable rather than findable and unpressable - and a tab
  arriving raises `StructureChanged` on the ribbon, which is the same news for a driver out of
  process that `TabActivated` is for one in it.
- `RibbonTabHeaderAutomationPeer`, so that a tab announces itself as a tab and can be chosen by
  something other than a click on a coordinate.

#### Presentation

- `RibbonContextualTabAccentBrush` and `RibbonContextualTabAccentHeight`: the line a contextual tab
  wears. Along the top edge, because the bottom one marks the tab on show and a contextual tab that
  is also the one on show has to say both things at once, and edge to edge rather than inset so that
  two of them side by side draw one unbroken line - which is where the coloured heading over a set of
  them goes, the day there is one.
- `RibbonContextualHeadingForegroundBrush` and `RibbonContextualTintOpacity` join the theme keys, and
  the tab strip is now a panel of this library's own: where a band starts and ends is where its first
  and last tab start and end, and only the thing that placed the tabs knows that.

#### What the ribbon says on its own account

- `RibbonStrings`, the few sentences the ribbon says on its own account: what a group's launcher is
  called, what the button a folded group becomes is called, and the four the chevron uses - two for
  a ribbon that simplifies when it is collapsed and two for one that minimises, because a button
  announcing that it minimises a ribbon it is about to simplify is worse than one that says nothing.
- `RibbonStrings.ContextualTabNameFormat`, in nine languages: what a screen reader is told a
  contextual tab is. The accent line above it says it is one only to somebody looking at the strip,
  and what makes a contextual tab worth having is that it was not there a moment ago.
- `RibbonStrings.ContextualTabInGroupNameFormat`, in nine languages: what a contextual tab under a
  heading announces itself as, which takes the tab's name and then the heading's. A tab that
  announced only its own name would leave out exactly the half the band adds, and the band itself is
  out of the automation tree, because saying it twice is worse than saying it once for somebody who
  cannot see that the two are the same thing.
