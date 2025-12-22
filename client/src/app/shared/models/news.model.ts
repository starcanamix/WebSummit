export interface News {
    id: number;
    title: string;
    description: string;
    picture: PictureModel;
    publishTime: Date;
};

export interface PictureModel {
    url: string;
}
