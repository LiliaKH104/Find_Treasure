PROJECT = TreasureHunt/TreasureHunt.csproj
CONFIG = Release

all: build

build:
	dotnet build $(PROJECT) -c $(CONFIG)

run:
	dotnet run --project $(PROJECT)

clean:
	dotnet clean $(PROJECT)

rebuild: clean build

.PHONY: all build run clean rebuild
