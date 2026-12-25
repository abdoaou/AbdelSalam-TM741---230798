# Project Structure

## Organization

All backend code, server, and database files are now organized in the `backend/` folder.

```
FinaleYearProject-V2/
├── backend/                    # All backend code
│   ├── server.js              # Main server file
│   ├── .env                   # Environment variables
│   ├── config/
│   │   └── database.js        # Database configuration
│   ├── controllers/           # Request handlers
│   │   ├── AuthController.js
│   │   └── BreathingTechniqueController.js
│   ├── services/              # Business logic
│   │   ├── AuthService.js
│   │   └── BreathingTechniqueService.js
│   ├── repositories/          # Data access layer
│   │   ├── UserRepository.js
│   │   └── BreathingTechniqueRepository.js
│   ├── routes/                # API routes
│   │   ├── authRoutes.js
│   │   └── breathingRoutes.js
│   ├── middleware/            # Express middleware
│   │   └── auth.js
│   └── database/              # Database files
│       └── schema.sql         # Database schema
│
├── js/                        # Frontend JavaScript
│   └── authModal.js
├── Images/                    # Image assets
├── *.html                     # Frontend HTML files
├── *.css                      # Frontend CSS files
├── package.json               # Node.js dependencies
└── README files               # Documentation
```

## Running the Server

### From project root:
```bash
npm start
# or
node backend/server.js
```

### From backend folder:
```bash
cd backend
node server.js
```

## Environment Variables

The `.env` file should be in the `backend/` folder with:
```env
DB_SERVER=localhost
DB_NAME=MindBalanceDB
DB_INSTANCE=MSSQLLocalDB
PORT=3000
NODE_ENV=development
JWT_SECRET=your-secret-key
```

## Benefits of This Structure

✅ **Clean separation** - Backend code is isolated from frontend  
✅ **Easy to deploy** - Backend can be deployed separately  
✅ **Better organization** - All related files in one place  
✅ **Easier maintenance** - Clear structure for team collaboration  

