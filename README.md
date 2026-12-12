# Infohazard.Core Documentation

## Table of Contents

- [Infohazard.Core Documentation](#infohazardcore-documentation)
  - [Table of Contents](#table-of-contents)
  - [Introduction](#introduction)
  - [Documentation and Support](#documentation-and-support)
  - [License](#license)
  - [Installation](#installation)
    - [Method 1 - Package Manager](#method-1---package-manager)
    - [Method 2 - Git Submodule](#method-2---git-submodule)
    - [Method 3 - Add To Assets](#method-3---add-to-assets)
    - [Method 4 - Asset Store](#method-4---asset-store)
  - [Setup](#setup)
    - [General Setup](#general-setup)
    - [SRP Setup](#srp-setup)
  - [Demos](#demos)
    - [Attributes](#attributes)
    - [Pooling and Timing](#pooling-and-timing)
    - [Quartic Solver](#quartic-solver)
    - [Tags and Trigger Volume](#tags-and-trigger-volume)
    - [Unique name](#unique-name)
  - [Features Guide](#features-guide)
    - [Attributes](#attributes-1)
    - [Data Structures](#data-structures)
    - [Pooling](#pooling)
    - [Timing](#timing)
    - [Tags](#tags)
    - [Unique Names](#unique-names)
    - [Utility](#utility)
    - [Editor Tools](#editor-tools)
    - [Miscellaneous](#miscellaneous)
  - [Integrations](#integrations)
    - [Addressables](#addressables)

## Introduction

Infohazard.Core is a collection of systems and utilities that I’ve found super helpful in making many different kinds of games, so I hope you find it helpful too! This document will cover setup and basic usage of the code in Infohazard.Core.
You can find full API documentation here and in the code.

## Documentation and Support

[API Docs](https://www.infohazardgames.com/docs/Infohazard.Core/html/)

[Tutorial Playlist](https://www.youtube.com/playlist?list=PLpnNr8QNHD90TDqamYqA95ENh4eIQVvhS)

[Discord](https://discord.gg/V2jTnpS8zZ)

## License

If Infohazard.Core is acquired from the Unity Asset Store, you must follow the Unity Asset Store license.
The open-source repository uses the [MIT license](https://opensource.org/licenses/MIT).
You are welcome to have your own packages or assets depend on this package.

## Installation

### Method 1 - Package Manager

Using the Package Manager is the easiest way to install the package to your project. Simply install the project as a git URL. Note that if you go this route, you will not be able to make any edits to the package.

1. In Unity, open the Package Manager (Window > Package Manager).
2. Click the '+' button in the top right of the window.
3. Click "Add package from git URL...".
4. Paste in `https://github.com/infohazardgames/Infohazard.Core.git`.
5. Click Add.

### Method 2 - Git Submodule

Using a git submodule is an option if you are using git for your project source control. This method will enable you to make changes to the package, but those changes will need to be tracked in a separate git repository.

1. Close the Unity Editor.
2. Using your preferred git client or the command line, add `https://github.com/infohazardgames/Infohazard.Core.git` as a submodule in your project's Packages folder.
3. Re-open the Unity Editor.

If you wish to make changes when you use this method, you'll need to fork the package repo. Once you've made your changes, you can submit a pull request to get those changes merged back to this repository if you wish.

1. Fork this repository. Open your newly created fork, and copy the git URL.
2. In your project's Packages folder, open the package repository.
3. Change the `origin` remote to the copied URL.
4. Make your changes, commit, and push.
5. (Optional) Open your fork again, and create a pull request.

### Method 3 - Add To Assets

If you wish to make changes to the library without dealing with a git submodule (or you aren't using git), you can simply copy the files into your project's Assets folder.

1. In the main page for this repo, click on Code > Download Zip.
2. Extract the zip on your computer.
3. Make an Infohazard.Core folder under your project's Assets folder.
4. Copy the `Editor` and `Runtime` folders from the extracted zip to the newly created folder.

### Method 4 - Asset Store

If you’d rather use the asset store than the package manager, you can get the project [here](https://assetstore.unity.com/packages/add-ons/infohazard-core-utility-library-235104).
Simply add it to the project as you would any other asset.

## Setup

### General Setup

The only setup required beyond installation is to add references to the Infohazard.Core assembly if you are using an assembly definition. If you are using the default assemblies (such as Assembly-CSharp), nothing is needed here. You may also wish to have your editor assembly (if you have one) reference Infohazard.Core.Editor. In order to reference the generated GameTag file, you must also add a reference to Infohazard.Core.Data.

### SRP Setup

If you are using a scriptable render pipeline (URP, HDRP, etc) and wish to run the demos, you will need to upgrade the materials using your render pipeline's material upgrade system. The materials you'll need to upgrade are in `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Materials` and `Assets/Plugins/Infohazard/Demos/Shared Demo Assets/Materials`.

## Demos

The following demo scenes are provided to cover the various features of Infohazard.Core.

### Attributes

This demo, located at `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Scenes/Demo_Attributes.unity`, demonstrates how you can use the various attributes provided in Infohazard.Core to improve your parameter editing experience.

### Pooling and Timing

This demo, located at `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Scenes/Demo_PoolingAndTiming.unity`, shows how to use the object pooling system to improve performance when spawning many objects, and how to use a timer to control the timing of this spawning (as well as using the pause system).

### Quartic Solver

This demo, located at `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Scenes/Demo_QuarticSolver.unity`, demonstrates how to use the math utility to solve a quartic equation. This functionality is useful for scenarios such as aiming at an accelerating target.

### Tags and Trigger Volume

This demo, located at `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Scenes/Demo_TagsAndTriggerVolume.unity`, demonstrates how to use the TriggerVolume script to set up triggers in the editor, as well as how to use a tag mask to filter which objects are considered by the trigger.

### Unique name

This demo, located at `Assets/Plugins/Infohazard/Demos/Infohazard.Core/Scenes/Demo_UniqueName.unity`, demonstrates how to use the UniqueName system to reference and find specific objects without having a direct reference (such as if they are in another scene).

## Features Guide

### Attributes

The package provides several PropertyAttributes that you can use in your scripts to customize how serialized fields are drawn in the inspector. To use any of these attributes, simply add `[AttributeName]` in front of a serialized field in a script. You can also check out the drawers for these attributes in the Editor/Attributes directory.

#### AssetDropdown
The `[AssetDropdown]` attribute is used to show a dropdown menu on a field whose type is a UnityEngine.Object reference. It will find all assets in your project that match this type and display them as options in the dropdown. The standard drag/drop interface still works as well. This functionality is also available in the `[Expandable]` attribute.
#### ConditionalDraw
The `[ConditionalDraw]` attribute is used to conditionally hide a serialized field in the inspector depending on some other condition. The supplied condition should be the name of another serialized field in the same script. You can also optionally pass in a value to compare that condition field with, and whether they must be equal or unequal to display the field.
#### DrawSingleChildProperty
The `[DrawSingleChildProperty]` attribute is used to render a hierarchy of fields as just a single value. Say you have a struct called Data with a string field called _name. Adding `[DrawSingleChildProperty(“_name”)]` to a field of type Data would cause just the _name field to be drawn in the inspector.
#### EditNameOnly
The `[EditNameOnly]` attribute displays a Unity Object reference field as a text entry, which is used to control the name of the referenced object. If the reference is set to null, the standard drag-drop box is used.
#### Expandable
The `[Expandable]` attribute is used to optionally draw the child properties of a Unity Object reference field, such that the referenced object can be edited without changing the inspector context. If the type of the field is not a GameObject or Component and is not abstract, new instances can also be created from the inspector. If the type specified is abstract, has child classes, or a required interface is specified, then the type of object to be created can be chosen from a dropdown. Additionally, a dropdown is provided to select assets from the project, similar to `[AssetDropdown]`.
#### MustImplement
The `[MustImplement]` attribute is used on a Unity Object reference field to restrict values to implement one or more interfaces. While Unity does not support serializing references to interfaces directly, you can use this attribute on a field of type Object to allow both ScriptableObjects and MonoBehaviours that implement your interface. This functionality is also provided in the `[Expandable]` attribute.
#### TypeSelect
The `[TypeSelect]` attribute is used on a string field to show a dropdown where any valid C# type can be selected. The selected type is saved in the string as its full class name. This attribute is useful with the TypeUtility class to find the selected type.
#### HelpBox
The `[HelpBox]` attribute is used to add additional information on a serialized field for the user. It will add a clickable ? button that toggles a help box containing the given text. Note that unlike other attributes, `[HelpBox]` requires the use of a custom editor. This is to enable support for additional custom drawers (since Unity only allows one custom drawer on each serialized field). To support help boxes, draw the SerializedProperty in your custom editor using `CoreDrawers.DrawPropertyWithHelpBoxSupport(property);`. You can safely use this on all properties regardless of whether they actually contain a help box.
#### AutoAssignComponent
The `[AutoAssignComponent]` attribute automatically searches and assigns component references on self. This only works on serializable types (no interfaces) and only takes affect when the object is viewed in the inspector. It has no effect at runtime.
#### NewObjectName
The `NewObjectNameAttribute` base class enables providing custom logic for naming objects created by `[Expandable]` fields. You can create a subclass of this attribute and override `GetNewObjectName` to determine the name of the new objects. See `ExampleNewObjectNameAttribute` for an example of how to use this attribute.
### Data Structures
#### ListQueue
The `ListQueue<T>` class is an implementation of a queue data structure similar to C#’s Queue class. The main difference is that a ListQueue implements the IList interface and allows you to access any element of the queue whenever you want, while still maintaining O(1) performance for normal Enqueue and Dequeue operations (as long as there is capacity available).
### Pooling
The library provides a simple object pooling system under the Pooling directory. Object pooling means that instead of instantiating and destroying GameObjects as needed, we deactivate them and reactivate them to avoid constantly allocating and deallocating memory.
#### Spawnable
To start working with the pooling system, simply add the Spawnable script to your prefabs and then instantiate/destroy them using Spawnable.Spawn and Spawnable.Despawn. Note that Awake/OnDestroy will only be called when the objects are actually created and destroyed; if you want an event when the object is spawned, use the OnSpawned and OnDespawned messages. Note that if a prefab does not contain a Spawnable script, using Spawnable.Spawn and Spawnable.Despawn is the same as Instantiate and Destroy. This allows you to spawn and despawn objects without worrying about whether they're pooled or not. All of my libraries use this system, so they are compatible with pooling.
#### PoolManager
The pooling system needs a PoolManager to work. You can either place one PoolManager per scene, have a global instance that is never destroyed, or simply let the system create the manager itself. To create it manually, just add this script to an empty GameObject and you’re good to go. You can use the ClearInactiveObjects() method on PoolManager.Instance to destroy any inactive pooled objects, such as when you change scenes.
PooledTrail, PooledParticleEffect
Attach these scripts to TrailRenderer and ParticleSystem GameObjects to make them play nicely with the pooling system.
#### SpawnRef
The `SpawnRef` and `SpawnRef<T>` structs provide serialized references to spawnable prefabs. Use `Retain` and `Release` to control whether the pool for the referenced prefab is kept warm; once all `SpawnRef`s to a prefab are released, the pool can be emptied to free memory.
### Timing
The Timing directory contains some useful utilities to deal with in-game time.
#### PassiveTimer
PassiveTimer is a serializable data type used to create timers in your scripts. You can use it to create ability cooldowns and durations, weapon reloads, and other common game functionality. Simply call Initialize() when your script initializes, then use the timer's various methods. See the API docs for more info.
#### Pause
The Pause system is built to do exactly that - pause the game. Just set Pause.IsPaused to true and time will freeze, then set it to false to resume time at its previous speed. The game will automatically unpause if you change scenes. You should avoid running game logic if the game is paused.
#### TimeToLive
This script destroys or despawns an object some number of seconds after it is spawned. It is compatible with the pooling system.
### Tags
This system is meant to make working with GameObject tags in your scripts much easier and less error-prone.
#### Tag
This class provides string constants for all default tags. So instead of writing target.CompareTag(“Player”) you could write target.CompareTag(Tag.Player).
#### TagMask
Using a serialized field of type TagMask allows users to pick tags in the editor from a dropdown instead of typing them, just like the Unity-provided LayerMask. It also allows selecting multiple tags without using an array. Extension methods are provided for common tag operations so that a TagMask can be used in place of a string tag. For example, you can say target.CompareTag(tagMask), which will return true if target’s tag is equal to any of the tags in tagMask.
#### GameTag
This file is generated based on your custom tags, and lives in your project rather than in the package. You should be prompted to generate it if the system detects you have custom tags, or you can use the Tools > Infohazard > Generate > Update GameTag.cs command. Once this file is generated, your game tags will automatically be available for selection in a TagMask, and you can refer to them as constants in code through the generated GameTag class (you will need to reference the Infohazard.Core.Data assembly if you are using assembly definitions).
### Unique Names
The UniqueName system enables you to assign names to objects that can be referenced across scenes and assets. You can then easily find the active object using that name (if one exists). This system uses ScriptableObjects to store the names so that you can easily see what names are available to reference, and can avoid having to type out the names and potentially make mistakes. Furthermore, these unique names can be changed without breaking references, since they are stored as object references.
#### UniqueNameList
A UniqueNameList asset is how you start creating a list of unique names. You can have multiple UniqueNameLists in your project, or you can use just one. This is purely for organizational purposes. You can create a UniqueNameList using Assets > Create > Infohazard > Unique Name List.
#### UniqueNameListEntry
A UniqueNameListEntry is the actual unique name, which is organized under a UniqueNameList and used both by objects with unique names and objects using the system to find named objects. UniqueNameListEntries should be created through the UniqueNameList inspector.
#### UniqueNamedObject
Attach this script to a GameObject to assign a unique name to it, and make it findable in the system. You can find one of these objects using the static method UniqueNamedObject.TryGetObject, passing in either a string or a UniqueNameListEntry.
### Utility
The Utility section contains a bunch of static methods to help with all kinds of common operations. See the API docs for each file for more info.
#### DebugUtility
Contains methods to draw a cube using Debug.DrawLine, and to pause the editor after a certain number of frames.
#### EnumerableUtility
Contains methods that combine common LINQ calls such as Select and Where into a single enumeration for better code optimization.
#### GameObjectUtility
Contains various methods for working with GameObjects and Transforms, such as destroying all the children of an object, setting an object’s layer recursively, and getting a path containing an object’s ancestor names.
#### MathUtility
Contains many useful math operations, such as constructing a Quaternion from any two axes, getting a vector with one component changed, solving polynomials up to degree 4 (quartic), and getting the point where two lines are closest to each other.
#### RandomUtility
Contains extension methods to System.Random such as generating 64-bit numbers.
#### StringUtility
String processing methods such as splitting a CamelCase string to have spaces between words.
#### TypeUtility
Provides methods to get a list of all loaded types using reflection, and to find a type based on its name.
### Editor Tools
#### Apply Transform
`Tools > Infohazard > Apply Transform`: This collection of menu items allows you to apply the position, rotation, and scale of a GameObject to its children. This is useful if you want to reset a parent object’s transform without affecting the childrens' global transforms.

The `Context Menu` option displays the list of menu items under your mouse cursor, making it ideal for a quick keyboard shortcut. The shortcut `Ctrl + Alt + A` is assigned by default, and it can be customized in the Unity shortcut manager.
#### Replace
`Tools > Infohazard > Replace`: This tool allows quickly replacing a GameObject in the scene with another prefab or GameObject. The new object will be placed at the same position, rotation, and scale as the original object, and will also inherit the original object's parent. By default, the shortcut `Ctrl + R` is assigned, but it can be customized in the Unity shortcut manager.
#### Open Scene
`Tools > Infohazard > Open Scene Context`: This tool allows you to quickly open a scene from the viewport. The `(Additive)` version will load or unload a scene while keeping the other scenes loaded. The default shortcuts are `Ctrl + Shift + O` for single loading and `Ctrl + Alt + O` for additive loading.
#### Fix Scene Camera Roll
`Tools > Infohazard > Fix Scene Camera Roll`: This tool will reset the scene camera’s roll to 0 degrees. This is useful in certain situations where the camera can become rolled.
### Miscellaneous
The remaining functionality provided by Infohazard.Core doesn’t fall nicely into one of the previous categories, but was still useful enough to include.
#### ProgressBar
Used to create health bars and other types of progress bars without using a Slider. It supports images that fill the bar using either the “filled” image type or by manipulating the RectTransform anchors.
#### SceneControl
Provides a static method to quit the game that works in a standalone build as well as in the editor. Also provides some methods to navigate to scenes. This is useful if you’re building a super quick main menu (such as in the last half hour of a game jam) and need to hook up your buttons as fast as possible.
#### SceneRef
A serializable type that allows you to have assignable scene references in your scripts without making the user type the scene name. Instead, they can simply drag in a scene asset. At runtime, you still access the scene by its name. Using a SceneRef also enables the reference to be maintained if a scene is renamed.
#### Singleton
You can inherit from this script in managers or other scripts that need to exist in the scene exactly once. A static Instance accessor is automatically provided, which will do a lazy search for the correct instance the first time it is used, or if the previous instance was destroyed. After that it will just return a cached instance.
#### SingletonAsset
Similar to Singleton, but for ScriptableObjects. You specify a path in your subclass where the instance should live (this must be under a Resources folder) and the editor will automatically handle loading and even creating this asset for you when needed.
#### TriggerVolume
A script that makes it easy to add events to a trigger collider. Provides both UnityEvents (assignable in the inspector) and normal C# events for when an object enters or leaves the trigger, and when all objects have left the trigger.
#### SimpleStateMachine
A basic code-only state machine implementation. Handles states and transitions with callbacks and transition conditions, as well as manual direct transitions. Each state has a key which can be any type you desire (typically an enum you create).
#### Entering Play Mode Without Reloading
All Infohazard packages support the Editor’s “Enter Play Mode Options”, so you can turn off both “Reload Domain” and “Reload Scene” for faster iteration.
- **Reload Domain:** static state is cleared automatically when play mode starts. If you write your own scripts with mutable statics, do the same with a method marked `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- **Reload Scene:** Unity doesn’t recreate the objects in the open scenes, so components that already ran in edit mode (`[ExecuteAlways]` or `[ExecuteInEditMode]`) don’t get Awake, OnEnable or Start again. That matters if they only set themselves up when `Application.isPlaying` is true. Implement `IPlayModeStartup` on such a component and Infohazard.Core will call its `PlayModeAwake`, `PlayModeEnable` and `PlayModeStart` when play mode starts, after Awake and OnEnable have run for everything else and before any Start. All three have empty default implementations, so you only need the ones you use. Keep your real setup in Awake, OnEnable and Start and have these methods call them (`void IPlayModeStartup.PlayModeAwake() => Awake();`), because Unity runs only those in builds and for objects spawned while playing. This only happens in the Editor, and only when scene reload is disabled.

## Integrations
Infohazard.Core directly supports integration with the following assets and packages:

### Addressables
Infohazard.Core has an extension package to support spawning Addressable prefabs through the spawn/pooling system. This extension can be very helpful when working with Addressables, even if you don't want to actually pool them.

Regardless of how you install the Addressables integration, you will need to install [UniTask](https://github.com/Cysharp/UniTask), either via the Package Manager or importing the .unitypackage.

If you downloaded Infohazard.Core from the Unity Asset Store, you can find the Addressables integration package at `Assets/Plugins/Infohazard/Infohazard.Core/Integrations/Infohazard.Core.Addressables.unitypackage`. Double click that package in Unity to extract the files into your project.

If you are using Infohazard.Core as a package or submodule, you can install the Addressables integration package from [Github](https://github.com/infohazardgames/Infohazard.Core.Addressables).