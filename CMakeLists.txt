cmake_minimum_required(VERSION 3.20)

project(PokerLogViewer LANGUAGES NONE)

set(SOLUTION_FILE "${CMAKE_SOURCE_DIR}/PokerLogViewer.sln")

add_custom_target(build ALL
    COMMAND dotnet build "${CMAKE_SOURCE_DIR}/PokerLogViewer.csproj" -c Release
    WORKING_DIRECTORY ${CMAKE_SOURCE_DIR}
)