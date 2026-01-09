# TransitionTECH HR System - Frontend

Vue 3 frontend application for the TransitionTECH HR System.

## Tech Stack

- Vue 3
- Vite
- Vue Router
- Pinia (State Management)
- Axios (HTTP Client)

## Project Structure

```
src/
├── assets/          # Static assets (images, logos)
├── components/      # Reusable Vue components
├── views/           # Page components
├── store/           # Pinia stores
├── services/        # API service layer
├── router/          # Vue Router configuration
├── App.vue          # Root component
├── main.js          # Application entry point
└── style.css        # Global styles
```

## Setup

1. Install dependencies:
```bash
npm install
```

2. Start development server:
```bash
npm run dev
```

The application will be available at http://localhost:5173

## Environment Variables

The `.env` file contains:
- `VITE_API_BASE_URL`: Backend API base URL (default: http://localhost:5000/api)

## API Proxy

Vite is configured to proxy `/api` requests to the backend server running on `http://localhost:5000`.

## Build

To build for production:
```bash
npm run build
```

The built files will be in the `dist` directory.
