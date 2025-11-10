# Giai đoạn 1: Build (Xây dựng)
# Sử dụng .NET SDK (chứa các công cụ build)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy file project (.csproj) trước và restore
# Điều này tận dụng cache của Docker, build sẽ nhanh hơn ở các lần sau
COPY ["UrlShortener.Api.csproj", "."]
RUN dotnet restore "./UrlShortener.Api.csproj"

# Copy toàn bộ source code (bao gồm cả wwwroot)
COPY . .
WORKDIR "/src/."
# Chạy publish MỘT LẦN DUY NHẤT. 
# Lệnh publish sẽ tự động build và gom tất cả file (cả wwwroot) vào /app/publish
RUN dotnet publish "./UrlShortener.Api.csproj" -c Release -o /app/publish

# Giai đoạn 2: Final (Chạy)
# Sử dụng ASP.NET runtime (nhẹ hơn SDK, chỉ để chạy)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Mở port BÊN TRONG container (để khớp với app .NET 8)
EXPOSE 8080

# Copy các file đã publish từ Giai đoạn 1 vào
COPY --from=build /app/publish .

# Lệnh để chạy ứng dụng của bạn
ENTRYPOINT ["dotnet", "UrlShortener.Api.dll"]