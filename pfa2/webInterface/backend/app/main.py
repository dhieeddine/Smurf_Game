import logging

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from .core.config import PORT
from .routes.analyze import router as analyze_router
from .routes.deploy import router as deploy_router
from .routes.health import router as health_router
from .routes.chat import router as chat_router

logger = logging.getLogger("uvicorn.error")

app = FastAPI(title="Net2Terraform API")

logger.info(f"Initializing Net2Terraform API on port {PORT}")

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=False,
    allow_methods=["*"],
    allow_headers=["*"],
)

logger.info("CORS middleware enabled")

app.include_router(health_router)
app.include_router(analyze_router)
app.include_router(deploy_router)
app.include_router(chat_router)

logger.info("All routers registered successfully")


if __name__ == "__main__":
    import uvicorn

    uvicorn.run(
        "app.main:app",
        host="0.0.0.0",
        port=PORT,
        reload=True,
    )
