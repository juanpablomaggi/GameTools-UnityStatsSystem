# Changelog

All notable changes to the Services System will be documented in this file.

## [1.0.1] - 2026-02-17

### Fixed

- **ServiceEntryDrawer** - Fixed issue where empty service entries were not displayed in the dropdown
  - Modified namespace filtering logic to include types with null or empty namespaces

---

## [1.0.0] - 2026-02-17

### Added

- **ServiceLocator** - Static service container with generic registration and retrieval
  - `Register<T>(T service)` - Generic service registration
  - `Register(Type type, object service)` - Type-based registration
  - `Get<T>()` - Generic service retrieval with exception handling
  - `IsRegistered<T>()` - Service existence checking
  - `Clear()` - Service cleanup

- **IGameService** - Base interface for all services
  - `Initialize()` - Service initialization method
  - `IsInitialized` - Initialization status property
  - `GetInterfaceType()` - Declares the type to register as (default: implementation type)

- **GameServicesInitializer** - MonoBehaviour for automatic service registration and initialization
  - Registers services from ServiceConfig
  - Initializes all services on Awake()
  - Respects GetInterfaceType() for flexible registration

- **ServiceConfig** - ScriptableObject for service configuration
  - Stores list of ServiceEntry items
  - Lazy-loads service instances via GetInstance()
  - Accessible via **Create > Game > ServiceConfig**

- **ServiceEntry** - Serializable service definition
  - Type-to-string mapping via AssemblyQualifiedName
  - Lazy instance creation with caching
  - Type property drawer for quick selection in Inspector

- **Editor Components**
  - `ServiceConfigEditor` - Reorderable list interface for managing services
  - `ServiceEntryDrawer` - Dropdown property drawer for service selection
  - `ServiceConfigPreferences` - Project settings provider for quick access

- **Complete Unit Test Coverage**
  - `ServiceLocatorTests` - 11 tests covering registration, retrieval, and cleanup
  - `ServiceEntryTests` - 5 tests for service instantiation and caching
  - `GameServicesInitializerTests` - 5 tests for initialization flow
  - All tests follow Arrange-Act-Assert pattern with single assertions

- **Documentation**
  - Comprehensive README with examples
  - Best practices and usage patterns
  - Architecture overview
  - Getting started guide

### Technical Details

- **C# Version**: 9.0
- **.NET Target**: .NET Framework 4.7.1
- **Unity Compatibility**: 2020.3 LTS and later
- **Dependencies**: None (standalone, uses only .NET Standard APIs)