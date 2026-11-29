#### 0.0.2
* Support **Terminal.Gui 2.6.0**. `View.AssignHotKeys` changed from `bool` to
  `Nullable<bool>` in Terminal.Gui 2.6.0; the generated property DSL now exposes it as
  `Nullable<bool>` (consistent with other nullable props such as `BorderStyle`), so this
  is a source-breaking change for consumers that set `AssignHotKeys` directly.
* Pin the packaged Terminal.Gui dependency exactly (`[2.6.0]`) instead of an open
  minimum, so an incompatible Terminal.Gui can no longer be resolved by consumers.
* Regenerated the `.gen.fs` sources against Terminal.Gui 2.6.0 (adds e.g. the
  `View.TextChanging` event and `NumericUpDown.CanEdit`).
* Added render regression tests covering the nullable `AssignHotKeys` prop.

#### 0.0.1
* First public release as **Elminal** (`Terminal.Gui.Elminal` on NuGet), a community fork of
  `Terminal.Gui.Elmish` by Daniel Hardt, published on NuGet under a new package ID.
* Targets .NET 10 and Terminal.Gui 2.4.17.
* Typed, Feliz-style view DSL with retained native-view reconciliation.
* Declarative collections, Elmish components with intents, and application-wide shortcuts.
* Public application handbook published at https://amine-mejaouel.github.io/Terminal.Gui.Elminal/.

#### 0.1.0 - Samstag, 27. April 2019
* Initial release

#### 0.1.1 - Sonntag, 28. April 2019
* better example app
* file dialog integration
* remove elmish dependency, because of need modifications

#### 0.1.2 - Montag, 29. April 2019
* added list view, scroll view and message box examples
* message box wrapper
* file dialog wrapper
* addtional Props for ScrollView
* add Terminal.Gui dependecy to nuget

#### 0.1.3 - Thursday, 09. May 2019
* Program.quit added
* TextBox delete/backspace issue fixed - also on Miguel side fixed (Terminal.Gui 0.23)
* CAPS LOCK Support fixed from "Kit" (added also on Miguels side)
* min requirement for netcore to 2.0 reduced

#### 0.1.4 - Friday, 23. August 2019
* Subscription Support

#### 0.1.5 - Sunday, 25. August 2019
* repacking nuget, because some old dll sneaked into the last package.

#### 0.1.6 - Tuesday, 08. Oktober 2019
* fixing "random gibberish" issue 9

#### 0.1.7 - Saturday, 01. August 2020
* add StatusBar support
* add Date and Time Field support
* uplifing to the latest Terminal.Gui (Thanks Chet)
* move to dotnet tools (Thanks Chet)
* cleanup dependencies (Thanks Chet)


#### 2.0.164-preview1 - June, 14th 2022
* Major Rewrite:
* Feliz-styled DSL
* Diffing

#### 2.0.172 - August, 20th 2022
* Update latest Terminal.Gui (1.72)
* Bugfix Messagebox-Helper Exception on Cancel Dialog
* Added the Wizard (Example under Wizard)

#### 2.1.172 - August, 21th 2022
* Bugfixes for event sigantures #19

#### 2.2.1140 - September, 24th 2023
* Bump to Terminal.Gui Version 1.14
* Add Tab-View Support! Thanks to Christian Sheridan (@sheridanchris)
* Add Menu Bar support
* Fix Missing Focus on clicking on button
* Adding Items to a Tree View. Thanks again to Christian Sheridan (@sheridanchris)
