Musica musica1 = new Musica();
musica1.Nome = "Roxane";
musica1.Artista = "The Police";
musica1.Duracao = 273;
musica1.SetDisponivel (true);
Console.WriteLine(musica1.GetDisponivel());

Musica musica2 = new Musica();
musica2.Nome = "Vertigo";
musica2.Artista = "U2";
musica2.Duracao = 367;
musica2.SetDisponivel(true);
Console.WriteLine(musica1.GetDisponivel());

musica1.ExibirFichaTecnica();
musica2.ExibirFichaTecnica();
