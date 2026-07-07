create extension if not exists "pgcrypto";

-- ==========================================================
-- USERS
-- ==========================================================

create table if not exists users
(
    id uuid primary key default gen_random_uuid(),

    name varchar(120) not null,
    email varchar(180) not null unique,
    password_hash text not null,

    -- Criptografado com AES
    cpf_encrypted text,

    created_at timestamptz not null default now(),
    updated_at timestamptz
);

-- ==========================================================
-- VEHICLES
-- ==========================================================

create table if not exists vehicles
(
    id uuid primary key default gen_random_uuid(),

    user_id uuid not null,

    name varchar(120) not null,
    brand varchar(80),
    model varchar(80),
    year smallint,

    plate varchar(10),

    -- Criptografado com AES
    renavam_encrypted text,

    created_at timestamptz not null default now(),
    updated_at timestamptz,

    constraint fk_vehicle_user
        foreign key (user_id)
        references users(id)
        on delete cascade,

    constraint chk_vehicle_year
        check (year is null or year >= 1900)
);

create index if not exists idx_vehicle_user
    on vehicles(user_id);

-- ==========================================================
-- FUEL ENTRIES
-- ==========================================================

create table if not exists fuel_entries
(
    id uuid primary key default gen_random_uuid(),

    vehicle_id uuid not null,

    -- FuelTypeEnum
    fuel_type integer not null,

    gas_station varchar(120) not null,
    fuel_brand varchar(80),

    total_amount numeric(10,2) not null,
    liters numeric(10,3) not null,

    odometer_km integer not null,

    filled_at timestamptz not null,

    created_at timestamptz not null default now(),
    updated_at timestamptz,

    constraint fk_fuel_vehicle
        foreign key (vehicle_id)
        references vehicles(id)
        on delete cascade,

    constraint chk_total_amount
        check (total_amount > 0),

    constraint chk_liters
        check (liters > 0),

    constraint chk_odometer
        check (odometer_km >= 0)
);

create index if not exists idx_fuel_vehicle
    on fuel_entries(vehicle_id);

create index if not exists idx_fuel_date
    on fuel_entries(filled_at desc);

create index if not exists idx_fuel_vehicle_date
    on fuel_entries(vehicle_id, filled_at desc);