# Homespace

A 2017 space-game prototype exploring a Unity client, an ASP.NET Core API, and
shared C# game models.

<img src="Homespace.Client/Assets/Resources/Sprites/ShipSprite.png" alt="Original Homespace ship sprite" width="240">

*Original prototype artwork, not a gameplay screenshot.*

## Engineering focus

- **Client:** refresh transport, an action queue, remote-task tracking, and squad-slot UI.
- **Server:** timed exploration and mining, recipe-based crafting, refresh endpoints,
  and Entity Framework Core persistence.
- **Shared models:** requests, results, game entities, and recipes across the client
  and server boundary.

The client networking is partial: refresh is implemented, while the backend has
broader gameplay endpoints. This is a historical prototype, not a complete game
or a supported service.

## Explore the source

The recorded editor version is **Unity 2017.1.1p3**. Open `Homespace.Client` and
inspect `Assets/Scenes/SceneGame.unity` and the scripts alongside it.

A complete build requires restoring the shared assembly and Json.NET dependency,
the historical server project configuration, and a local SQL database configuration.
The repository does not currently include all of those build inputs. Supply the
server connection string externally through `ConnectionStrings__Homespace`;
startup fails if it is missing. Do not use historical hosted-service settings.
A fresh build has not been verified, and no
automated test suite or CI workflow is included.
