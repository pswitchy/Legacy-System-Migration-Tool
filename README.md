# Legacy System Migration Tool (The Analytical)

A powerful utility designed to assist in migrating legacy .NET applications (ASP.NET Web Forms, WCF, etc.) to modern .NET 8 RESTful APIs. This tool helps developers analyze existing codebases for legacy patterns and automates parts of the modernization process.

## 🚀 Features

### Core Capabilities
*   **Legacy Code Analysis**: Scans source code to detect specific legacy patterns:
    *   **Data Structures**: `DataTable`, `DataSet`.
    *   **Frameworks**: `System.Web` dependencies.
    *   **Technical Debt**: `ArrayList`, generic `catch (Exception)`, synchronous `Thread.Sleep`.
*   **Transformation Engine**:
    *   Map legacy types to modern C# types.
    *   Auto-generate C# DTOs and ASP.NET Core Controllers.
*   **Scoring System**: Calculates a "Legacy Score" to prioritize refactoring efforts.

### Planned Features
*   **Technical Debt Visualization**: Charts and graphs for debt metrics.

## 🛠️ Tech Stack
*   **Language**: C# 12
*   **Framework**: .NET 8 (ASP.NET Core Web API)
*   **Testing**: xUnit

## 🏁 Getting Started

### Prerequisites
*   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Installation
1.  Clone the repository.
2.  Navigate to the solution directory:
    ```bash
    cd "Legacy System Migration Tool"
    ```
3.  Restore dependencies:
    ```bash
    dotnet restore
    ```

### Running the Tool
1.  Start the API project:
    ```bash
    dotnet run --project LegacySystemMigrationTool.API
    ```
2.  Open your browser and navigate to the Swagger UI (usually `http://localhost:5000/swagger` or similar, check console output).

### Usage Example
**Endpoint**: `POST /api/Analysis`

**Request Body**:
```json
{
  "sourceCode": "public void OldMethod() { DataTable dt = new DataTable(); }",
  "filePath": "OldService.cs"
}
```

**Response**:
```json
{
  "filePath": "OldService.cs",
  "legacyScore": 20,
  "findings": [
    "Usage of Legacy Data Structures (DataTable/DataSet) detected."
  ],
  "technicalDebtIndicators": []
}
```

### Transformation Example
**Endpoint**: `POST /api/Transformation/generate`

**Request Body**:
```json
{
  "className": "Customer",
  "schema": {
    "Id": "System.Int32",
    "FullName": "System.String",
    "IsActive": "System.Boolean"
  }
}
```

**Response**:
```json
{
  "dtoCode": "public class Customer ...",
  "controllerCode": "using Microsoft.AspNetCore.Mvc; ..."
}
```

## 🤝 Contributing
Contributions are welcome! Please submit a pull request or open an issue to discuss new features.
