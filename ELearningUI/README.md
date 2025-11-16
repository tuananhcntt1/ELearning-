# ELearning UI

Web UI for the ELearning application.

[[_TOC_]]

# Contributing rules

Please follow these rules when contributing to the project. Failure to follow rules will lead to your merge requests not being approved!
- Use lower-case for acronyms in class, method, file names (e.g. `CourseDto`, `CourseVm`, **NOT** `CourseDTO`, `CourseVM`)
- Fix all easy warnings (e.g. unused namespaces, excess async keyword,...). Run `dotnet build` or `dotnet run` in the `hcm25_fr_net_01/ELearningUI/src/WebApp` to report all warnings if Visual Studio doesn't already do so.
- When you need to change existing DTOs or view models, **TELL** the team first!
- DTOs should be completely the same as backend. View models can be different.
- Put DTO enums in `DTOs/Enums`. If a view model use the same enum as its DTO, re-use the enum in `DTOs/Enums`. For enums only used by view models, put them into `ViewModels/Enums`.
- Format code using CSharpier before merging into `dev` (see [below](#format-code))
- If an exception only displays toast message or shows in model state, catch it inside controller then call approriate error notify methods (see [below](#error-handling)). If an exception should return error page to user, let the middleware catch it, no handling in controller needed

# How to run
To run with Visual Studio:
1. Open the solution WebApp in `hcm25_fr_net_01/ELearningUI/src/WebApp` in Visual Studio
2. Click Debug > Start Without Debugging or Start With Debugging
3. The default browser will automatically launch with the web app (at https://localhost:8009 or https://localhost:8010)

**Note:** When running in debug mode, exceptions handled by middlewares will still pause the app.

You can run without Visual Studio using the command line by:
1. Open the command line and navigate to `hcm25_fr_net_01/ELearningUI/src/WebApp`
2. Run `dotnet run`
3. Open the browser and open https://localhost:8009 or https://localhost:8010. The browser will not auto open like with Visual Studio.

# Format code

**You should format your code** before committing/merging into `dev` with [CSharpier](https://csharpier.com/):
- Run `dotnet tool restore` command in `hcm25_fr_net_01/ELearningUI` to install the tool
- Run `dotnet csharpier format .` command in the above folder or its sub-folders to format code using the tool.

You can run the tool on save in Visual Studio by installing the [CSharpier](https://marketplace.visualstudio.com/items?itemName=csharpier.CSharpier) extension then turn on  *Reformat with CSharpier on Save* under *Tools > Options > CSharpier > General*.

# Folder structure
`ELearningUI/src`: Source code of the app
- `ApiClients`: API client classes to talk with API services
- `Controllers`: Controller classes
- `DTOs`: DTO classes for requests/responses with API clients
- `Exceptions`: Custom exception classes made just for this app
- `Interfaces`: Interfaces for the services
- `MappingProfiles`: AutoMapper mapping profiles for mapping between DTOs and view models.
- `Middlewares`: Custom middlewares made just for this app
- `Models`: View model classes for communicating with views
- `Properties`: Configuration files such as `launchSettings.json`
- `Views`: Razor view files
    - `Shared`: Layout views
       - `Partials`: Partial views

`ELearningUI/tests`: Test code for the app

# Technical design

This is an ASP.NET MVC application with these main components:
- **API clients:** Communicates with API services
- **Controllers:** Handles user input, call API clients to run business logic, creates view models, returns appropriate views to user.
- **Views**: UI display code (Razor view)

`API clients <-----DTOs-----> Controllers <-----View models-----> Views`

## API clients

Each API client class (in `ApiClients` folder) contains methods (e.g. `GetCourses()`, `UpdateUserProfile()`) to send requests (as DTO) to one API service (E.g. ELearningApi for the ELearning API service). If the request succeeds, the method returns DTO containing the response data. If the request fails due to bad HTTP status code, `ApiHttpException` or its subclass (in `Exceptions/ApiClient` folder) is thrown:
- `ApiNotFoundException`: 404 Not Found status code
- `ApiBadRequestException`: 400 Bad Request status code (usually validation error from server)
- `ApiUnauthorizedException`: 401 Unauthorized status code (usually validation error from server)
- `ApiForbiddenException`: 403 Forbidden status code (usually validation error from server)
- `ApiHttpException`: Other bad status codes

Clients must implement from interfaces in `Interfaces` folder and inherit from `BaseApiClient` class. `BaseApiClient` class contains common request and response handling code for all API clients. Clients are registered to the app using `AddHttpClient<TClientInterface, TClient>()` method in Program.cs. 

Check the `ELearningApi` class in `ApiClients` and `IELearningApi` interface `Interfaces` folders and doc comment in the constructor of `BaseApiClient` for example on how to create a new client.

## Controllers

All controllers (in `Controllers` folder) inherits from `CustomController` which contains commonly used methods (e.g. display toast messages). 

Each controller action method usually contain code to call API clients, map between view models and DTOs (using AutoMapper), and return views. Controllers always use view models to send data to views. Toast messages are sent via `TempData` (there are already methods to do this, you should not use `TempData` yourself).

### Error handling

API client calls may throw exceptions. For vast majority of exceptions, a middleware will redirect to the appropriate error page (e.g. `StatusCodes/404`). However, in POST/PUT/DELETE and similar action methods in controllers, you should catch `ApiBadRequestException` (which is usually validation error from server) and use `NotifyError(ApiHttpException)` method to show the exception's message on a toast and display its `Errors` as form validation errors. Do similar for any exception you wish to display via toast message or form validation errors instead of error page.

```c#
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Update(int id, ExampleInputVM viewModel)
{
    var inputDto = _mapper.Map<ExampleInputDto>(viewModel);

    try
    {
        ExampleDto resultDto = await _exampleApiClient.Update(id, inputDto);
        NotifySuccess("Updated successfully.");
        return RedirectToAction(nameof(Details), new { id = resultDto.Id });
    }
    catch (ApiBadRequestException exception)
    {
        NotifyError(exception, "Failed to update example.");
        return View(viewModel);
    }
}
```

### Useful methods in `CustomController`
`void NotifySuccess(string message)`: Display success message toast.
- `message`: Message content

`void NotifyError(string message)`: Display error message toast.
- `message`: Message content

`void NotifyError(ApiHttpException exception, string? toastPrefix = null)`: Display `ApiHttpException`'s message and errors as toast and model validation errors.
- `exception`: `ApiHttpException` instance
- `toastPrefix`: Prefix for the toast message (e.g. explaining which operation has failed)

`void NotifyError(IDictionary<string, List<string>> modelErrors, string toastMessage)`: Display error message toast and model validation errors.
- `modelErrors`: Model validation errors
- `toastMessage`: Toast message content

`void DisplayModelFieldError(string field, IEnumerable<string> errors)`: Display validation errors for a model field.
- `field`: Model field name
- `errors`: Validation errors

# Mock API

A mock API server using [Wiremock.NET](https://github.com/wiremock/WireMock.Net) ([Docs](https://github.com/wiremock/WireMock.Net/wiki)) is set up so API clients can be tested when the app is running. The server receives a request, look at mapping files in `Mocks/__admin/mappings` to decide which mock response in `Mocks/__admin/data` to send back. 

## Use the mock API

To use the mock API, choose the `https-mock` or `http-mock` profile (using the debug button on Visual Studio toolbar) when running the app. The mock server will automatically start on port 9000 when the app starts and API clients will use it instead of the real server.

## Add mock responses

`Mocks/__admin/mappings/` contains **mapping files** which specify which requests will return which responses. Each file looks like this:
```jsonc
[
  {
    // Any GET request to path "/Example/1" will match this mapping and return the below response.
    "Request": {
      // Set HTTP methods this mapping will match with.
      "Methods": [ "get" ],
      "Path": {
        "Matchers": [
          {
            "Name": "RegexMatcher",
            // Set URL path regex this mapping will match with. ".+"  means matching anything that exists.
            "Pattern": "/Example/.+",
            "IgnoreCase": true
          }
        ]
      }
    },
    // A 200 OK response will return with the JSON body specified in `BodyAsFile`.
    "Response": {
      // Set HTTP status code for the response
      "StatusCode": 200,
      "Headers": {
        "Content-Type": "application/json"
      },
      // Files in Mocks/__admin/data contain JSON response bodies
      "BodyAsFile": "Mocks/__admin/data/example-get.json",
      "UseTransformer": true,
      "UseTransformerForBodyAsFile": true
    }
  },
]
```

The mock API will return a response with JSON body in `Mocks/__admin/data/example-get.json` when a request matches the above mapping:
```jsonc
{
  "isSuccess": true,
  "message": "",
  "statusCode": 200,
  "errors": null,
  "timestamp": "2025-06-04T14:27:55",
  "data": {
    "id": "4",
    "name": "Alice Skeet",
    "dateOfBirth": "2001-01-01"
  }
}
```


This is an array so there can be many mappings in one file. There should be one mapping file for each API resource. Each file contains mappings for different requests to a particular resource.

Aside from matching requests via HTTP methods and URL paths, you can also match by JSON body which is useful to mock bad request/validation error response.

```jsonc
{
    // Any POST or PUT request to path "/Example" or "/Example/1" and has "name": "Admin" in JSON body will match this mapping and return the below response.
    "Request": {
        "Methods": [ "post", "put" ],
        "Path": {
        "Matchers": [
            {
                "Name": "RegexMatcher",
                // "*" means optionally match anything.
                "Pattern": "/Example/*",
                "IgnoreCase": true
            }
        ]
        },
        // Match JSON body with "name": "Admin".
        "Body": {
            "Matcher": {
                "Name": "JsonPartialMatcher",
                // Remember to escape special characters like double quotes here.
                "Pattern": "{ \"name\": \"Admin\" }"
        }
        }
    },
    // A 400 Bad Request response will return with the JSON body specified in "BodyAsFile".
    "Response": {
        "StatusCode": 400,
        "Headers": {
        "Content-Type": "application/json"
        },
        "BodyAsFile": "Mocks/__admin/data/bad-request.json",
        "UseTransformer": true,
        "UseTransformerForBodyAsFile": true
    }
}
```

Aside from matching by HTTP `Methods`, URL `Path`, JSON `Body` like above, you can also match by query `Params`, `Headers`, `Cookies` (useful for mocking authentication) as well. Look at [this document](https://github.com/wiremock/WireMock.Net/wiki/Request-Matching) for more info. Values can be matched in different manners such as wildcards, regex, exact match,... via [matchers](https://github.com/wiremock/WireMock.Net/wiki/Request-Matchers). Set `Matcher.Name` to select a matcher.

You can also use [response templating](https://github.com/wiremock/WireMock.Net/wiki/Response-Templating) with Handlebars to return different response body depending  on query params, request body,... This is advanced. Only use this if you really need it.

### Debug mapping failures

You can check what requests the mock server has received and which mappings were matched by opening https://localhost:9000/__admin/requests in a browser.
If a mapping fails to match a request, you can use this to debug. Check [this document](https://github.com/wiremock/WireMock.Net/wiki/Request-Matching-Tips) for more info. 

> **Tip:** Install the [JSON Formatter](https://chromewebstore.google.com/detail/json-formatter/bcjindcccaagfpapjjmafapmmgkkhgoa?hl=en) extension to view JSON easier in Chrome/Edge browsers.
