using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// The stage is baked into the editable scene. All positions below are in local space.
public sealed class PierArt
{
    readonly Dictionary<string, Material> paints = new Dictionary<string, Material>();
    const string Wood="B98754", DarkWood="805035", Mint="78C9AD", Ink="254D50", White="FFF1CE",
        Sun="FFBC32", Red="EB684E", Blue="428C9E", Ice="A0EAEB", Sea="49ACB2", Skin="AB714B";
    Material Paint(string hex)
    {
        if (paints.TryGetValue(hex,out var m)) return m;
        string dir="Assets/Art"; if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets","Art");
        string file=dir+"/Cor-"+hex+".mat"; m=AssetDatabase.LoadAssetAtPath<Material>(file);
        if(m==null){m=new Material(Shader.Find("Standard")); ColorUtility.TryParseHtmlString("#"+hex,out Color c);
            m.color=c;m.SetFloat("_Glossiness",.12f);AssetDatabase.CreateAsset(m,file);}
        paints[hex]=m; return m;
    }
    static Transform Group(Transform parent,string name,float x=0,float y=0,float z=0)
    {
        var tr=new GameObject(name).transform; tr.SetParent(parent,false);tr.localPosition=new Vector3(x,y,z);return tr;
    }
    Transform Part(Transform p,string n,PrimitiveType type,Vector3 pos,Vector3 shape,string color)
    {
        var g=GameObject.CreatePrimitive(type);g.name=n;var t=g.transform;t.SetParent(p,false);t.localPosition=pos;t.localScale=shape;
        var collider=g.GetComponent<Collider>();if(collider) Object.DestroyImmediate(collider);
        g.GetComponent<Renderer>().sharedMaterial=Paint(color);return t;
    }
    Transform Box(Transform p,string n,float x,float y,float z,float w,float h,float d,string c)
        =>Part(p,n,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),c);
    Transform Egg(Transform p,string n,float x,float y,float z,float w,float h,float d,string c)
        =>Part(p,n,PrimitiveType.Sphere,new Vector3(x,y,z),new Vector3(w,h,d),c);
    Transform Post(Transform p,float x,float z,float h)
        =>Part(p,"Pilar",PrimitiveType.Cylinder,new Vector3(x,h/2-.35f,z),new Vector3(.21f,h/2,.21f),DarkWood);

    public void Make(FeiraGame game)
    {
        var root=Group(null,"Mercado do Cais");game.harbor=root.gameObject.AddComponent<HarborCrowd>();var sea=Group(root,"Porto e embarcações");
        Box(sea,"Água",0,-1.17f,0,200,.22f,200,Sea);
        var rng=new System.Random(7);
        for(int i=0;i<170;i++)
        {
            float x=(float)rng.NextDouble()*40-20,z=(float)rng.NextDouble()*34-13;
            if(Mathf.Abs(x)<6 && Mathf.Abs(z)<4.3f)continue;
            Egg(sea,"Ondulação",x,-1.042f,z,.23f+(float)rng.NextDouble()*1.1f,.024f,.065f,i%4==0?"B4E7CD":"79C7BD");
        }
        for(int i=0;i<3;i++)
        {
            float x=i==0?-10.8f:i==1?10.6f:6.9f;float z=i==0?4.7f:i==1?-2:9.9f;
            var b=Group(sea,"Barco",x,-.86f,z);b.localRotation=Quaternion.Euler(0,22+i*31,0);
            Egg(b,"Casco",0,.06f,0,1.55f,.6f,3.5f,i%2==0?Red:Blue);
            Egg(b,"Borda",0,.25f,0,1.35f,.28f,3.15f,White);
            Egg(b,"Porão",0,.36f,0,1.07f,.1f,2.7f,DarkWood);
            for(int j=-1;j<2;j++)Box(b,"Banco",0,.46f,j*.78f,1.01f,.11f,.22f,Wood);
            Box(b,"Remo",.7f,.5f,-.15f,.07f,.09f,2.2f,Sun).localRotation=Quaternion.Euler(0,-20,0);
            if(i==0)game.boat=b;
            if(i==1)game.harbor.ferry=b;
        }
        var dock=Group(root,"Tablado");
        Box(dock,"Estrutura",0,-.40f,1.55f,17.2f,.65f,10.95f,DarkWood);
        for(int i=0;i<34;i++) Box(dock,"Tábua",0,-.09f,-3.83f+i*.32f,17.25f,.17f,.309f,i%4==0?"D7A66C":i%3==0?"DEB480":"E6BF8D");
        for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j+=2)Post(dock,8.30f*i,1.50f+5.25f*j,.82f);
        // Front promenade provides separate space for the arriving queue.
        Box(dock,"Passarela de desembarque",0,-.26f,-4.57f,11.58f,.40f,1.72f,DarkWood);
        for(int k=0;k<34;k++)Box(dock,"Prancha da passarela",-5.57f+k*.338f,-.035f,-4.57f,.325f,.09f,1.70f,k%3==0?"CD9966":"D9AE7C");
        Box(dock,"Rampa da lancha",-4.75f,-.16f,-5.45f,1.12f,.11f,.72f,Wood).localEulerAngles=new Vector3(-22,0,0);
        // Four stations surround a clear central aisle.
        game.stands=new Transform[5];game.stands[0]=Group(root,"01 • Máquina",-4.45f,0,.1f);
        var m=game.stands[0];Box(m,"Motor",0,.62f,0,1.8f,1.23f,1.8f,Blue);
        Box(m,"Cobertura",0,1.28f,0,1.9f,.18f,1.9f,Ice);
        Box(m,"Visor",0,.8f,-.92f,1.28f,.53f,.07f,Ink);
        for(int i=0;i<4;i++)Box(m,"Veneziana",-.46f+i*.29f,.73f,-.965f,.12f,.21f,.04f,Ice);
        game.lamp=Egg(m,"Luz de produção",.53f,1.46f,-.36f,.21f,.22f,.21f,Sun);
        var panel=Group(m,"Painel solar",0,1.68f,.27f);panel.localEulerAngles=new Vector3(-18,0,0);
        Box(panel,"Moldura",0,0,0,1.95f,.11f,1.21f,White);
        for(int k=0;k<5;k++)for(int j=0;j<3;j++)Box(panel,"Célula",-.75f+k*.375f,.073f,-.38f+j*.38f,.35f,.035f,.35f,"355D85");
        var cool=game.stands[1]=Group(root,"02 • Térmica",0,0,2.77f);
        Box(cool,"Caixa térmica",0,.49f,0,2.85f,.98f,1.27f,Mint);
        Box(cool,"Aro",0,1.0f,0,2.94f,.12f,1.37f,White);
        Box(cool,"Cavidade",0,1.07f,0,2.61f,.045f,1.08f,Ink);
        Box(cool,"Tampa",0,1.42f,.6f,2.84f,.74f,.12f,Ice).localEulerAngles=new Vector3(-16,0,0);
        game.blocks=new Transform[4];for(int i=0;i<4;i++)game.blocks[i]=Box(cool,"Bloco de gelo",-.96f+i*.64f,1.21f,0,.49f,.35f,.66f,Ice);
        var fish=game.stands[2]=Group(root,"03 • Peixaria",4.45f,0,.1f);
        Box(fish,"Bancada",0,.56f,0,1.75f,1.11f,2.28f,Red);
        Box(fish,"Pedra",0,1.14f,0,1.89f,.13f,2.39f,White);
        for(int j=0;j<3;j++)Fish(fish,-.12f,1.29f,-.65f+j*.63f,j==0?Blue:j==1?Mint:Red);
        var counter=game.stands[3]=Group(root,"04 • Balcão",0,0,-3.02f);
        Box(counter,"Balcão de entrega",0,.43f,0,3.05f,.86f,1.07f,Sun);
        for(int i=0;i<8;i++)Box(counter,"Friso",-1.33f+i*.38f,.43f,-.55f,.10f,.75f,.05f,White);
        Box(counter,"Madeira",0,.91f,0,3.25f,.16f,1.25f,DarkWood);
        Box(counter,"Papel de embrulho",-.4f,1.02f,0,1.5f,.025f,.77f,White);
        game.stands[4]=Group(root,"05 • Composteira");
        var compost=game.stands[4];
        Box(compost,"Balde",0,.53f,0,1.34f,1.06f,1.10f,"597C51");
        Box(compost,"Aro",0,1.07f,0,1.41f,.13f,1.18f,White);
        Box(compost,"Entrada",0,1.14f,0,1.13f,.06f,.88f,DarkWood);
        Egg(compost,"Folha",.17f,.65f,-.565f,.34f,.15f,.04f,Mint).localEulerAngles=new Vector3(0,0,30);
        for(int i=0;i<game.stands.Length;i++)game.stands[i].position=PierMap.Stations[i];
        Obstacles(root);
        // Open awning over the rear edge, leaving the whole aisle visible.
        var aw=Group(root,"Toldo listrado",0,0,6.91f);
        Post(aw,-4.65f,0,3.45f);Post(aw,4.65f,0,3.45f);
        Box(aw,"Travessa",0,2.9f,0,9.7f,.13f,.18f,DarkWood);
        for(int i=0;i<14;i++)
        {
            float x=-4.48f+i*.69f;string col=i%2==0?Red:White;
            Box(aw,"Lona",x,3.07f,.45f,.695f,.12f,1.64f,col).localEulerAngles=new Vector3(9,0,0);
            Egg(aw,"Babado",x,3.03f,-.34f,.69f,.48f,.11f,col);
        }
        for(int i=0;i<4;i++){var crate=Group(root,"Engradado",-7.35f+i%2*1.08f,0,5.47f+i/2*.86f);
            Box(crate,"Fundo",0,.19f,0,.98f,.38f,.73f,DarkWood);
            for(int j=-1;j<=1;j+=2)Box(crate,"Ripa",0,.46f,j*.35f,1.02f,.20f,.08f,Wood);
            for(int k=0;k<5;k++)Egg(crate,"Limão",-.30f+(k%3)*.29f,.46f,(k/3-.4f)*.35f,.28f,.28f,.28f,"9FC659");
        }
        // Metal studs, fish baskets, rope fenders and a striped life ring finish the dock.
        for(int side=-1;side<=1;side+=2)for(int i=0;i<12;i++)
            Egg(dock,"Cravo",side*8.33f,.012f,-3.5f+i*.90f,.075f,.022f,.075f,DarkWood);
        for(int j=0;j<2;j++){
            var barrel=Group(root,"Cesto de pesca",7.13f-j*.92f,0,5.87f);
            Part(barrel,"Palha",PrimitiveType.Cylinder,new Vector3(0,.34f,0),new Vector3(.74f,.34f,.74f),Wood);
            for(int k=0;k<3;k++)Part(barrel,"Aro de corda",PrimitiveType.Cylinder,new Vector3(0,.12f+k*.23f,0),new Vector3(.77f,.03f,.77f),DarkWood);
            Fish(barrel,0,.71f,0,Blue,.6f);
        }
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;var bead=Egg(dock,"Boia salva-vidas",-4.5f+Mathf.Cos(a)*.37f,.12f,-2.75f+Mathf.Sin(a)*.37f,.31f,.19f,.31f,(i/3)%2==0?Red:White);
        }
        game.avatar=Person(root,"Feirante",0,0,0,true);game.visitor=Person(root,"Freguês",1.1f,0,-3.71f,false);
        game.avatar.position=PierMap.Spawn;game.harbor.guest=game.visitor;game.visitor.localEulerAngles=new Vector3(0,180,0);
        game.heldIce=Box(game.avatar,"Gelo na mão",0,.83f,-.36f,.43f,.36f,.43f,Ice);
        game.heldBox=Group(game.avatar,"Pedido pronto",0,.82f,-.39f);Box(game.heldBox,"Caixa",0,0,0,.73f,.28f,.48f,Wood);Fish(game.heldBox,0,.20f,0,Blue,.51f);
        Box(game.heldBox,"Gelo",-.24f,.205f,.08f,.14f,.13f,.14f,Ice);
        game.rawFish=Group(game.avatar,"Peixe sem gelo",0,.87f,-.46f);Fish(game.rawFish,0,0,0,Blue,.84f);
        PopulateMarket(root,game);
        var lighting=Group(root,"Sol do cais");var sun=lighting.gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.intensity=.79f;sun.color=new Color(1,.93f,.81f);
        sun.shadows=LightShadows.Soft;sun.shadowStrength=.52f;sun.shadowBias=.025f;lighting.rotation=Quaternion.Euler(49,-34,0);
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.29f,.33f,.35f);
        RenderSettings.reflectionIntensity=.16f;RenderSettings.sun=sun;game.sun=sun;
    }
    void PopulateMarket(Transform root,FeiraGame game)
    {
        var market=Group(root,"Pessoas da feira");
        var life=market.gameObject.AddComponent<MarketLife>();life.player=game.avatar;game.life=life;
        life.residents=new Transform[MarketLife.Roles.Length];
        for(int i=0;i<life.residents.Length;i++){
            var role=MarketLife.Roles[i];
            var person=Person(market,role.Name,role.Home.x,0,role.Home.z,false,i);
            person.localScale=Vector3.one*(i==7?.67f:.82f+(i%5)*.038f);
            person.localRotation=Quaternion.Euler(0,role.Facing,0);
            life.residents[i]=person;
            if(i==10||i==14){
                Box(person,"Caixa de entrega",0,.78f,-.46f,.76f,.39f,.55f,DarkWood);
                for(int k=0;k<2;k++)Box(person,"Ripa do caixote",0,.67f+k*.22f,-.74f,.78f,.12f,.04f,Wood);
                for(int k=0;k<3;k++)Egg(person,"Limão",-.23f+k*.21f,1.00f,-.49f,.22f,.19f,.21f,"9FC659");
            }else if(i==4||i==6||i==9||i==11||i==12){
                Egg(person,"Cesto de compras",.43f,.48f,-.18f,.48f,.42f,.39f,Wood);
                Box(person,"Alça",.43f,.71f,-.18f,.06f,.20f,.07f,DarkWood);
                Egg(person,"Fruta",.47f,.64f,-.19f,.18f,.18f,.18f,Red);
            }else if(i<4){
                Box(person,"Avental de trabalho",0,.60f,-.28f,.50f,.58f,.07f,i==3?Ice:White);
                Box(person,"Bolso do avental",0,.51f,-.33f,.29f,.17f,.04f,i==2?Red:Blue);
            }
        }
    }
    void Obstacles(Transform root)
    {
        string[] names={"Pilha de caixas","Varal de redes","Carrinho de mão","Barris de sal"};
        for(int i=0;i<PierMap.Cargo.Length;i++){
            Rect r=PierMap.Cargo[i];
            var g=Group(root,names[i],r.center.x,0,r.center.y);
            float w=r.width,d=r.height;
            if(i==0){
                for(int j=0;j<3;j++){
                    float x=j==1?w*.23f:-w*.23f, y=j==2?.72f:0;
                    Box(g,"Caixote",x,y+.33f,0,w*.48f,.66f,d,DarkWood);
                    for(int k=0;k<3;k++)Box(g,"Ripas",x,y+.14f+k*.2f,-d*.5f,w*.48f,.13f,.05f,Wood);
                    Box(g,"Cantoneira",x,y+.34f,-d*.52f,.10f,.69f,.06f,Sun);
                }
            }else if(i==1){
                Post(g,-w*.46f,0,1.55f);Post(g,w*.46f,0,1.55f);
                Box(g,"Suporte de rede",0,1.22f,0,w,.1f,.12f,White);
                for(int k=0;k<12;k++)Box(g,"Trama",-w*.43f+k*w*.078f,.78f,0,.045f,.84f,.05f,Ink);
                for(int k=0;k<4;k++)Box(g,"Corda",0,.41f+.2f*k,0,w*.9f,.05f,.055f,Mint);
                for(int k=0;k<4;k++)Egg(g,"Boia",-w*.41f+k*w*.27f,1.22f,0,.19f,.19f,.15f,Red);
                Box(g,"Rede dobrada",0,.13f,0,w*.87f,.22f,d,Blue);
            }else if(i==2){
                Box(g,"Carroceria",0,.54f,0,w,.49f,d*.83f,Red);
                Box(g,"Encomenda",0,1.01f,.15f,w*.76f,.53f,d*.52f,Wood);
                Box(g,"Cinta",0,1.29f,.15f,.13f,.06f,d*.53f,Sun);
                Box(g,"Pegador",0,.74f,-d*.48f,w*.85f,.12f,.14f,Ink);
                for(int side=-1;side<=1;side+=2)
                    for(int k=-1;k<=1;k+=2)Egg(g,"Roda",side*w*.46f,.22f,k*d*.29f,.16f,.43f,.43f,Ink);
            }else{
                for(int k=-1;k<=1;k+=2){
                    float x=k*w*.23f;
                    Part(g,"Tonel",PrimitiveType.Cylinder,new Vector3(x,.46f,0),new Vector3(.78f,.46f,.88f),Wood);
                    for(int j=0;j<2;j++)Part(g,"Aro",PrimitiveType.Cylinder,new Vector3(x,.22f+j*.46f,0),new Vector3(.81f,.045f,.91f),Ink);
                    Box(g,"Tampa",x,.925f,0,.48f,.045f,.17f,White);
                }
            }
        }
    }
    void Fish(Transform p,float x,float y,float z,string col,float size=1)
    {
        var f=Group(p,"Peixe",x,y,z);f.localScale=Vector3.one*size;
        Egg(f,"Corpo",0,0,0,.91f,.25f,.33f,col);
        Box(f,"Cauda",.48f,0,0,.25f,.08f,.25f,col).localRotation=Quaternion.Euler(0,45,0);
        Egg(f,"Olho",-.26f,.09f,-.09f,.085f,.085f,.085f,Ink);
    }
    Transform Person(Transform p,string n,float x,float y,float z,bool chef,int look=-1)
    {
        string[] shirts={"D95849","4C7887","9163A1","D49939","CF547D","519D88","537BA5","D88A4E","365B74","BD6751","4F7A6D","AB7363","7772A4","439AA0","B57241"};
        string[] skins={Skin,"945E46","D69F72","7D5041","BA8260","E1AB82"};
        string[] hairs={"473529","292A29","594238","84715E"};
        var a=Group(p,n,x,y,z);
        string shirt=chef?"299792":look<0?"BE6F9B":shirts[look%shirts.Length];
        string skin=look<0?Skin:skins[look%skins.Length];
        string hair=look<0?DarkWood:hairs[look%hairs.Length];
        for(int i=-1;i<=1;i+=2){Egg(a,i<0?"Passo E":"Passo D",i*.185f,.15f,-.035f,.28f,.30f,.38f,Ink);
            Egg(a,"Manga",i*.39f,.78f,0,.29f,.39f,.31f,shirt);Egg(a,"Mão",i*.38f,.64f,-.11f,.22f,.23f,.22f,skin);}
        Egg(a,"Corpo",0,.68f,0,.79f,.92f,.64f,shirt);
        if(chef){Box(a,"Avental",0,.61f,-.275f,.49f,.54f,.09f,White);Box(a,"Bolso",0,.55f,-.328f,.29f,.14f,.04f,Sun);}
        Egg(a,"Cabeça",0,1.32f,0,.77f,.77f,.72f,skin);
        Egg(a,"Nariz",0,1.28f,-.353f,.15f,.15f,.15f,skin);
        foreach(int i in new[]{-1,1})Egg(a,"Olho",i*.14f,1.39f,-.313f,.07f,.10f,.065f,Ink);
        Egg(a,"Cabelo",0,1.56f,.045f,.78f,.39f,.73f,hair);
        if(chef){Egg(a,"Lenço",0,1.64f,0,.82f,.28f,.75f,Sun);Egg(a,"Nó do lenço",.34f,1.72f,.15f,.32f,.22f,.25f,Sun);}
        else if(look>=0 && look%4==1){
            Egg(a,"Boné",0,1.63f,0,.76f,.28f,.71f,Blue);
            Egg(a,"Aba do boné",0,1.58f,-.29f,.60f,.08f,.48f,Blue);
        }else if(look>=0 && look%4==2){
            Egg(a,"Coque",0,1.73f,.23f,.51f,.46f,.52f,hair);
            Egg(a,"Faixa",0,1.56f,.01f,.80f,.15f,.74f,Red);
        }else if(look>=0 && look%4==3){
            for(int k=0;k<5;k++){
                float angle=k*Mathf.PI*.4f;
                Egg(a,"Cacho",Mathf.Cos(angle)*.23f,1.61f,Mathf.Sin(angle)*.22f,.45f,.36f,.44f,hair);
            }
        }else {Egg(a,"Chapéu",0,1.65f,0,.99f,.13f,.84f,White);Egg(a,"Copa",0,1.77f,0,.65f,.28f,.64f,Wood);}
        return a;
    }
}
