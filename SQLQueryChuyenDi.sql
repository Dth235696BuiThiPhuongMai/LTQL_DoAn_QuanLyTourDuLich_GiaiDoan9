select * from ChuyenDi
delete from ChuyenDi

DECLARE @i INT = 1;

-- Thời gian bắt đầu
DECLARE @CurrentDate DATETIME = '2017-01-01';

WHILE @i <= 500
BEGIN
    -- ID chuyến đi: CD0001 → CD0500
    DECLARE @MaChuyen NVARCHAR(10) = CONCAT('CD', RIGHT('000' + CAST(@i AS NVARCHAR(3)), 4));

    -- Chọn tuyến TD0001 → TD0100 ngẫu nhiên
    DECLARE @RandomIndex INT = 1 + ROUND(RAND() * 99, 0); 
    DECLARE @TuyenID NVARCHAR(10) = CONCAT('TD', RIGHT('000' + CAST(@RandomIndex AS NVARCHAR(3)), 4));

    -- Tăng thời gian khởi hành từng chuyến
    -- VD: mỗi chuyến cách nhau 1–3 ngày và 1–5 giờ ngẫu nhiên
    DECLARE @DaysToAdd INT = 1 + ROUND(RAND() * 2, 0);    -- 1 → 3 ngày
    DECLARE @HoursToAdd INT = 1 + ROUND(RAND() * 4, 0);   -- 1 → 5 giờ
    SET @CurrentDate = DATEADD(HOUR, @HoursToAdd, DATEADD(DAY, @DaysToAdd, @CurrentDate));

    INSERT INTO ChuyenDi (ID, TuyenDuLichID, GioKhoiHanh, TrangThai)
    VALUES (@MaChuyen, @TuyenID, @CurrentDate, 1);

    SET @i = @i + 1;
END