namespace Shared.Models;

public enum MeasurementStatusCode
{
    Found = 200,
    Created = 201,
    BadRequest = 400,
    NotFound = 404,
    AlreadyExists = 409,
    InternalServerError = 500
}