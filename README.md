# Elite Poker Unity Client

A Unity-based poker client for the Elite Poker Pro server system.

## 🎮 Overview

This Unity project provides a complete poker gaming experience with real-time multiplayer functionality, supporting various poker variants including Texas Hold'em, Omaha, and Pineapple.

## 🚀 Features

- **Real-time Multiplayer Poker** - Connect to live poker tables
- **Multiple Game Variants** - Texas Hold'em, Omaha, Pineapple
- **WebSocket Communication** - Real-time game updates and chat
- **User Authentication** - Secure login with JWT tokens
- **Auto-Action System** - Pre-configure betting actions
- **Responsive UI** - Optimized for multiple screen sizes
- **Avatar System** - Customizable player avatars
- **Multi-Table Support** - Play at multiple tables simultaneously

## 🛠️ Technical Requirements

- **Unity Version**: 2020.3 LTS or higher
- **Platforms**: Windows, macOS, iOS, Android
- **Server**: Requires Elite Poker Pro server running on port 8080

## 🔧 Setup & Configuration

### Prerequisites
1. Unity Hub installed
2. Unity 2020.3 LTS or higher
3. Elite Poker Pro server running locally or remotely

### Installation
1. Clone this repository
2. Open the project in Unity
3. Configure server settings in `Assets/Scripts/API/ApiSettings.cs`
4. Build and run

### Server Configuration
Update the server URL in `Assets/Scripts/API/ApiSettings.cs`:
```csharp
public static string serverUrl = "localhost:8080"; // Change to your server
```

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── API/           # Server communication
│   ├── UI/            # User interface components
│   └── Helpers/       # Utility classes
├── Scenes/            # Unity scenes
├── Prefabs/           # Reusable game objects
├── Sprites/           # Game graphics and UI elements
└── Audio/             # Sound effects and music
```

## 🔌 WebSocket Configuration

The client uses WebSocket connections for real-time communication:
- **Endpoint**: `/my-ws-direct` (direct WebSocket, no SockJS)
- **Authentication**: JWT token via cookie header
- **Protocol**: STOMP over WebSocket

## 🎯 Game Features

### Table Management
- Join/leave tables
- Buy-in and cash-out
- Multiple table support
- Table filtering and search

### Gameplay
- Real-time card dealing
- Betting controls (fold, call, raise, check)
- Auto-action system
- Hand evaluation and winner determination

### Social Features
- In-game chat
- Player avatars
- Friend system
- Tournament support

## 🚨 Troubleshooting

### Common Issues

1. **"Cannot connect to server"**
   - Check if server is running
   - Verify server URL in ApiSettings.cs
   - Check firewall/network settings

2. **WebSocket connection failures**
   - Ensure server supports `/my-ws-direct` endpoint
   - Check JWT token validity
   - Verify WebSocket handshake configuration

3. **Auto-action errors**
   - Check PlayerPreferences configuration
   - Verify table UUID handling

## 📝 Development Notes

- **WebSocket Implementation**: Uses websocket-sharp library
- **Authentication**: JWT-based with device tracking
- **State Management**: Event-driven architecture with ExecuteOnMainThread
- **Error Handling**: Comprehensive error logging and user feedback

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is proprietary software. All rights reserved.

## 📞 Support

For technical support or questions, please contact the development team.

---

**Elite Poker Pro** - Professional poker gaming platform
 






