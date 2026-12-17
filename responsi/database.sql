create table proyek (
    id_proyek int primary key generated always as identity,
    nama_proyek text not null,
    client text not null,
    budget int not null
);

-- 1 proyek bisa punya banyak developer
create table developer (
    id_dev int primary key generated always as identity,
    id_proyek int not null references proyek (id_proyek),
    nama_dev text not null,
    status_kontrak text not null check (status_kontrak in ('Fulltime', 'Freelance')),
    fitur_selesai int not null check (fitur_selesai >= 0),
    jumlah_bug int not null check (jumlah_bug >= 0)
);

insert into proyek (nama_proyek, client, budget) values
('Web Company Profile', 'CV Sejahtera', 8000000),
('Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
('E-Commerce Startup', 'PT Maju Mundur', 100000000),
('AI Fraud Detection', 'Unicorn Fintech', 150000000);

insert into developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) values
(1, 'Budi Santoso', 'Fulltime', 6, 2),
(2, 'Siti Rahma', 'Freelance', 4, 1),
(3, 'Rizky Pratama', 'Fulltime', 9, 5),
(4, 'Nadia Putri', 'Freelance', 12, 3),
(5, 'Dimas Saputra', 'Fulltime', 15, 4),
(5, 'Laras Wulandari', 'Freelance', 7, 0);

-- function untuk isi dropdown proyek

create or replace function proyek_select()
returns table (
    id_proyek int,
    nama_proyek text,
    budget int
)
language plpgsql
as
$$
begin
    return query
    select p.id_proyek, p.nama_proyek, p.budget
    from proyek p
    order by p.id_proyek;
end
$$;

-- function untuk CRUD

create or replace function dev_select()
returns table (
    id_dev int,
    nama_dev text,
    status_kontrak text,
    nama_proyek text,
    fitur_selesai int,
    jumlah_bug int,
    id_proyek int
)
language plpgsql
as
$$
begin
    return query
    select d.id_dev, d.nama_dev, d.status_kontrak, p.nama_proyek,
           d.fitur_selesai, d.jumlah_bug, d.id_proyek
    from developer d
    join proyek p on d.id_proyek = p.id_proyek
    order by d.id_dev;
end
$$;

create or replace function dev_insert(_id_proyek int, _nama text, _status text, _fitur int, _bug int)
returns int
language plpgsql
as
$$
begin
    insert into developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
    values (_id_proyek, _nama, _status, _fitur, _bug);
    if found then
        return 1;
    else
        return 0;
    end if;
end
$$;

create or replace function dev_update(_id int, _id_proyek int, _nama text, _status text, _fitur int, _bug int)
returns int
language plpgsql
as
$$
begin
    update developer set
        id_proyek = _id_proyek,
        nama_dev = _nama,
        status_kontrak = _status,
        fitur_selesai = _fitur,
        jumlah_bug = _bug
    where id_dev = _id;
    if found then
        return 1;
    else
        return 0;
    end if;
end
$$;

create or replace function dev_delete(_id int)
returns int
language plpgsql
as
$$
begin
    delete from developer where id_dev = _id;
    if found then
        return 1;
    else
        return 0;
    end if;
end
$$;
