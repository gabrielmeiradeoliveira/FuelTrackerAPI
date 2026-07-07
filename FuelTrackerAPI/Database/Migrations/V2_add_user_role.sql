alter table users
    add column if not exists role varchar(20) not null default 'User';

alter table users
    drop constraint if exists chk_users_role;

alter table users
    add constraint chk_users_role
        check (role in ('Admin', 'Basic', 'User'));
