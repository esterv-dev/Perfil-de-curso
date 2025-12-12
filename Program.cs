using PERFIL_de_curso_10_12_25;

Perfil teste = new Perfil();

            Perfil realista = new Perfil();
            Perfil investigativo = new Perfil();
            Perfil artistico = new Perfil();
            Perfil social = new Perfil();
            Perfil empreendedor = new Perfil();
            Perfil convencional = new Perfil();

            teste.Apresentacao();

      
            Console.WriteLine("1. Gosto de trabalhar com ferramentas, máquinas ou objetos.");
            realista.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Prefiro atividades práticas a discussões teóricas.");
            realista.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Gosto de consertar, montar ou construir coisas.");
            realista.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Prefiro ambientes organizados e tarefas manuais.");
            realista.Incrementar(int.Parse(Console.ReadLine()));

            int ver1 = realista.Pontuacao;

            Console.WriteLine("1. Gosto de resolver problemas complexos.");
            investigativo.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Tenho interesse em ciência, pesquisa ou experimentos.");
            investigativo.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Gosto de analisar informações e entender como as coisas funcionam.");
            investigativo.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Prefiro atividades que envolvam reflexão e lógica.");
            investigativo.Incrementar(int.Parse(Console.ReadLine()));

            int ver2 = investigativo.Pontuacao;

            Console.WriteLine("1. Gosto de criar, desenhar, inventar ou expressar ideias.");
            artistico.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Prefiro atividades com liberdade e sem regras rígidas.");
            artistico.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Gosto de música, artes visuais, escrita ou atuação.");
            artistico.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Sou imaginativo(a) e busco formas diferentes de fazer as coisas.");
            artistico.Incrementar(int.Parse(Console.ReadLine()));

            int ver3 = artistico.Pontuacao;

       
            Console.WriteLine("1. Gosto de ajudar, orientar ou cuidar de pessoas.");
            social.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Tenho facilidade para ouvir e compreender os outros.");
            social.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Prefiro atividades que envolvem ensinar ou apoiar alguém.");
            social.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.");
            social.Incrementar(int.Parse(Console.ReadLine()));

            int ver4 = social.Pontuacao;

       
            Console.WriteLine("1. Gosto de liderar, convencer ou motivar pessoas.");
            empreendedor.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Tenho iniciativa e gosto de tomar decisões.");
            empreendedor.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Prefiro desafios que envolvam resultados e metas.");
            empreendedor.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Gosto de criar projetos e colocar ideias em prática.");
            empreendedor.Incrementar(int.Parse(Console.ReadLine()));

            int ver5 = empreendedor.Pontuacao;

 
            Console.WriteLine("1. Gosto de organizar, planejar e manter tudo em ordem.");
            convencional.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("2. Prefiro atividades com regras claras e rotina.");
            convencional.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("3. Gosto de trabalhar com documentos, tabelas ou registros.");
            convencional.Incrementar(int.Parse(Console.ReadLine()));

            Console.WriteLine("4. Sou detalhista e cuidadoso(a) com informações.");
            convencional.Incrementar(int.Parse(Console.ReadLine()));

            int ver6 = convencional.Pontuacao;

            int[] vetor = new int[] { ver1, ver2, ver3, ver4, ver5, ver6 };

            teste.MaiorVetor(vetor, ver1, ver2, ver3, ver4, ver5, ver6);

            Console.WriteLine("\nPressione ENTER para encerrar...");
            Console.ReadLine();
        
    
