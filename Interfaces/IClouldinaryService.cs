using System;

namespace MyWebApplication.Interfaces;

public interface IClouldinaryService
{
public  Task <string> UploadImageAsync(IFormFile image);

public Task<string> UploadVideoAsync(IFormFile video);


public Task <string> UploadMultipleImageAsync(IFormFile imgArr);

}
