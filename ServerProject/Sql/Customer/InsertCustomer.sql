-- 插入新的客戶信息
INSERT INTO "Customers"
(
    name,
    gender,
    birth_date,
    id_type,
    id_number,
    address,
    phone,
    email,
    kyc_status,
    created_at,
    updated_at
)
VALUES
(
    @Name,
    @Gender,
    @BirthDate,
    @IdType,
    @IdNumber,
    @Address,
    @Phone,
    @Email,
    @KYCStatus,
    @CreatedAt,
    @UpdatedAt
)
RETURNING customer_id;